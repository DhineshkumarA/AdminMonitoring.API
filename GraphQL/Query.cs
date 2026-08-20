using AdminMonitoring.API.Data;
using AdminMonitoring.API.DTOs;
using AdminMonitoring.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminMonitoring.API.GraphQL
{
    public class Query
    {
        public async Task<DashboardDto> GetDashboard(
        [Service] LabelDbContext db)
    {
        var totalUsers = await db.Users.CountAsync();
        var totalTemplates = await db.Templates.CountAsync();
        var printJobs = await db.Labels.CountAsync();
        var totalCategories = await db.Categories.CountAsync();
        var totalCompanies = await db.Companies.CountAsync();

        var companyActivity = await db.Companies
            .Select(company => new CompanyActivityDto
            {
                CompanyId = company.Id,
                CompanyName = company.Name ?? "Unknown",

                UserCount = db.Users
                    .Count(user => user.CompanyId == company.Id),

                PrintJobs = db.Labels
                    .Count(label =>
                        db.Users.Any(user =>
                            user.Id.ToString() == label.UserUpdated &&
                            user.CompanyId == company.Id))
            })
            .Where(x => x.UserCount > 0 || x.PrintJobs > 0)
            .OrderByDescending(x => x.PrintJobs)
            .ToListAsync();

        var users = await db.Users
            .Where(u => db.Labels.Any(l => l.UserUpdated == u.Id.ToString()))
            .ToListAsync();

        var userActivity = new List<UserActivityDto>();

        foreach (var u in users)
        {
            var labels = await db.Labels
                .Where(l => l.UserUpdated == u.Id.ToString())
                .ToListAsync();

            var client = await db.Companies
                .Where(c => c.Id == u.CompanyId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();

            var user = new UserActivityDto
            {
                Id = u.Id,

                Name = $"{u.FirstName ?? ""} {u.LastName ?? ""}".Trim(),

                Templates = await db.Templates
                    .Where(t => t.UserUpdated == u.Id.ToString())
                    .CountAsync(),

                PrintJobs = labels.Count,

                Client = client ?? "Unknown",

                HourlyActivity = labels
                    .Where(l => l.DateStamp.HasValue)
                    .GroupBy(l => l.DateStamp!.Value.Hour)
                    .OrderBy(g => g.Key)
                    .Select(g => new HourlyActivityDto
                    {
                        Hour = $"{g.Key:D2}:00",
                        Count = g.Count()
                    })
                    .ToList(),

                UsageEvents = labels
                    .Where(l => l.DateStamp.HasValue)
                    .OrderByDescending(l => l.DateStamp)
                    .Take(10)
                    .Select(l => new UsageEventDto
                    {
                        Time = l.DateStamp!.Value.ToString("HH:mm"),
                        Action = "PRINT",
                        EventDetails = $"Label: {l.LabelId}, Template: {l.TemplateId}"
                    })
                    .ToList()
            };

            userActivity.Add(user);
        }

        userActivity = userActivity
            .OrderByDescending(x => x.PrintJobs)
            .Take(3)
            .ToList();
            

        foreach (var user in userActivity)
        {
            user.Percentage = printJobs > 0
                ? (int)Math.Round(
                    (double)user.PrintJobs / printJobs * 100)
                : 0;
        }

        var topUserPrintJobs = userActivity.Sum(x => x.PrintJobs);

        var othersPrintJobs = printJobs - topUserPrintJobs;

        var topUserIds = userActivity
            .Select(x => x.Id)
            .ToList();

        var othersLabels = await db.Labels
            .Where(l => l.UserUpdated != null)
            .ToListAsync();

        var allTemplates = await db.Templates
            .Where(t => t.UserUpdated != null)
            .ToListAsync();

        othersLabels = othersLabels
            .Where(l =>
            {
                if (long.TryParse(l.UserUpdated, out var userId))
                {
                    return !topUserIds.Contains(userId);
                }

                return false;
            })
            .ToList();

        var othersHourlyActivity = othersLabels
            .Where(l => l.DateStamp.HasValue)
            .GroupBy(l => l.DateStamp!.Value.Hour)
            .OrderBy(g => g.Key)
            .Select(g => new HourlyActivityDto
            {
                Hour = $"{g.Key:D2}:00",
                Count = g.Count()
            })
            .ToList();

        var othersTemplates = allTemplates
            .Where(t =>
            {
                if (long.TryParse(t.UserUpdated, out var userId))
                {
                    return !topUserIds.Contains(userId);
                }

                return false;
            })
            .Count();

        if (othersPrintJobs > 0)
        {
            userActivity.Add(new UserActivityDto
            {
                Id = 0,

                Name = "Others",

                Percentage = (int)Math.Round(
                    (double)othersPrintJobs / printJobs * 100),

                Templates = othersTemplates,

                PrintJobs = othersPrintJobs,

                Client = "Multiple",

                HourlyActivity = othersHourlyActivity,

                UsageEvents = new List<UsageEventDto>()
            });
        }


        var templatesByCategory = await db.Templates
            .GroupJoin(
                db.Categories,
                template => template.CategoryId,
                category => category.Id,
                (template, categories) => new
                {
                    template,
                    category = categories.FirstOrDefault()
                })
            .GroupBy(x => x.category != null && x.category.Name != null
                ? x.category.Name
                : "Uncategorized")
            .Select(g => new CategoryActivityDto
            {
                Category = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        var weeklyPrintActivityRaw = await db.Labels
            .Where(l => l.DateStamp.HasValue)
            .GroupBy(l => l.DateStamp!.Value.DayOfWeek)
            .Select(g => new
            {
                DayOfWeek = g.Key,
                PrintJobs = g.Count()
            })
            .ToListAsync();

        var daysOfWeekOrder = new[]
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday
        };

        var weeklyPrintActivity = daysOfWeekOrder
            .Select(day => new WeeklyActivityDto
            {
                Day = day.ToString(),
                PrintJobs = weeklyPrintActivityRaw.FirstOrDefault(x => x.DayOfWeek == day)?.PrintJobs ?? 0
            })
            .ToList();

        var activeThreshold = DateTime.UtcNow.AddMinutes(-15);
        var designersOnline = await db.Users
            .CountAsync(u => u.LastLogon.HasValue && u.LastLogon.Value >= activeThreshold);

        if (designersOnline == 0)
        {
            var todayUtc = DateTime.UtcNow.Date;
            designersOnline = await db.Users
                .CountAsync(u => u.LastLogon.HasValue && u.LastLogon.Value.Date == todayUtc);
        }

        var recentLabels = await db.Labels
            .OrderByDescending(l => l.DateStamp ?? l.DateStampInserted)
            .Take(100)
            .ToListAsync();

        string spoolQueueStatus = "HEALTHY";
        if (recentLabels.Any())
        {
            var failedCount = recentLabels.Count(l => l.Status == 2);
            var queuedCount = recentLabels.Count(l => l.Status == 0);
            var failRate = (double)failedCount / recentLabels.Count * 100;

            if (failRate > 15 || failedCount >= 10)
            {
                spoolQueueStatus = "CRITICAL";
            }
            else if (failRate > 5 || queuedCount > 15)
            {
                spoolQueueStatus = "WARNING";
            }
            else
            {
                spoolQueueStatus = "HEALTHY";
            }
        }

        return new DashboardDto
        {
            TotalUsers = totalUsers,
            TotalTemplates = totalTemplates,
            PrintJobs = printJobs,
            TotalCategories = totalCategories,
            TotalCompanies = totalCompanies,
            DesignersOnline = designersOnline,
            SpoolQueueStatus = spoolQueueStatus,
            UserActivity = userActivity,
            CompanyActivity = companyActivity,
            TemplatesByCategory = templatesByCategory,
            WeeklyPrintActivity = weeklyPrintActivity
        };
    }

        public async Task<List<UserActivityDto>> GetCompanyUsers(
            string companyId,
            [Service] LabelDbContext db)
        {
            var users = await db.Users
                .Where(u => u.CompanyId == companyId)
                .ToListAsync();

            var result = new List<UserActivityDto>();

            foreach (var u in users)
            {
                var printJobs = await db.Labels
                    .CountAsync(l => l.UserUpdated == u.Id.ToString());

                var templates = await db.Templates
                    .CountAsync(t => t.UserUpdated == u.Id.ToString());

                var client = await db.Companies
                    .Where(c => c.Id == u.CompanyId)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync();

                result.Add(new UserActivityDto
                {
                    Id = u.Id,

                    Name = $"{u.FirstName ?? ""} {u.LastName ?? ""}".Trim(),

                    Templates = templates,

                    PrintJobs = printJobs,

                    Client = client ?? "Unknown"
                });
            }

            return result
                .OrderByDescending(x => x.PrintJobs)
                .ToList();
        }

        public async Task<UserActivityDto?> GetUserActivity(
            long userId,
            [Service] LabelDbContext db)
        {
            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            var labels = await db.Labels
                .Where(l => l.UserUpdated == userId.ToString())
                .ToListAsync();

            var client = await db.Companies
                .Where(c => c.Id == user.CompanyId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();

            var templates = await db.Templates
                .Where(t => t.UserUpdated == userId.ToString())
                .CountAsync();

            var printJobs = labels.Count;

            return new UserActivityDto
            {
                Id = user.Id,

                Name = $"{user.FirstName ?? ""} {user.LastName ?? ""}".Trim(),

                Templates = templates,

                PrintJobs = printJobs,

                Client = client ?? "Unknown",

                HourlyActivity = labels
                    .Where(l => l.DateStamp.HasValue)
                    .GroupBy(l => l.DateStamp!.Value.Hour)
                    .OrderBy(g => g.Key)
                    .Select(g => new HourlyActivityDto
                    {
                        Hour = $"{g.Key:D2}:00",
                        Count = g.Count()
                    })
                    .ToList(),

                UsageEvents = labels
                    .Where(l => l.DateStamp.HasValue)
                    .OrderByDescending(l => l.DateStamp)
                    .Take(20)
                    .Select(l => new UsageEventDto
                    {
                        Time = l.DateStamp!.Value.ToString("HH:mm:ss"),

                        Action = "PRINT",

                        EventDetails =
                            $"Label: {l.LabelId}, Template: {l.TemplateId}"
                    })
                    .ToList()
            };
        }

        private static string? ExtractJsonField(string? jsonString, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(jsonString)) return null;
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(jsonString);
                if (doc.RootElement.TryGetProperty(propertyName, out var prop))
                {
                    return prop.GetString();
                }
            }
            catch
            {
                // ignore malformed json
            }
            return null;
        }

        public async Task<List<CategoryTemplateDto>> GetCategoryTemplates(
            string categoryName,
            [Service] LabelDbContext db)
        {
            var category = await db.Categories
                .FirstOrDefaultAsync(c => c.Name == categoryName);

            IQueryable<Template> templatesQuery;

            if (category != null)
            {
                templatesQuery = db.Templates.Where(t => t.CategoryId == category.Id);
            }
            else if (string.Equals(categoryName, "Uncategorized", StringComparison.OrdinalIgnoreCase))
            {
                var validCategoryIds = await db.Categories.Select(c => c.Id).ToListAsync();
                templatesQuery = db.Templates.Where(t => !validCategoryIds.Contains(t.CategoryId));
            }
            else
            {
                templatesQuery = db.Templates.Where(t => t.Name != null && t.Name.Contains(categoryName));
            }

            var templates = await templatesQuery.ToListAsync();

            var users = await db.Users.ToListAsync();
            var userMap = users.ToDictionary(u => u.Id.ToString(), u => $"{u.FirstName ?? ""} {u.LastName ?? ""}".Trim());

            var allLabels = await db.Labels
                .Select(l => new { l.Id, l.TemplateId, l.Fields })
                .ToListAsync();

            var templatePrintCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var lbl in allLabels)
            {
                var templateKey = lbl.TemplateId;
                if (string.IsNullOrWhiteSpace(templateKey) && !string.IsNullOrWhiteSpace(lbl.Fields))
                {
                    templateKey = ExtractJsonField(lbl.Fields, "template");
                }

                if (!string.IsNullOrWhiteSpace(templateKey))
                {
                    templatePrintCounts[templateKey] = templatePrintCounts.TryGetValue(templateKey, out var c) ? c + 1 : 1;
                }
            }

            var result = templates.Select(t =>
            {
                int printJobs = 0;
                if (templatePrintCounts.TryGetValue(t.Id.ToString(), out var countById))
                {
                    printJobs += countById;
                }
                else if (templatePrintCounts.TryGetValue(t.Id.ToString("N"), out var countByN))
                {
                    printJobs += countByN;
                }

                if (t.Name != null && templatePrintCounts.TryGetValue(t.Name, out var countByName))
                {
                    printJobs += countByName;
                }

                return new CategoryTemplateDto
                {
                    Id = t.Id.ToString(),
                    Name = t.Name ?? "Untitled Template",
                    PaperSize = t.PaperSize ?? "Standard",
                    Orientation = t.Orientation ?? "Portrait",
                    Version = t.Version,
                    Width = t.Width,
                    Height = t.Height,
                    Stable = t.Stable,
                    LockTemplate = t.LockTemplate,
                    DateStamp = t.DateStamp ?? t.DateStampInserted,
                    PrintJobs = printJobs,
                    Author = (t.UserUpdated != null && userMap.TryGetValue(t.UserUpdated, out var author)) ? author : (t.UserInserted != null && userMap.TryGetValue(t.UserInserted, out var insAuthor)) ? insAuthor : "Admin"
                };
            })
            .OrderByDescending(x => x.PrintJobs)
            .ThenByDescending(x => x.DateStamp)
            .ToList();

            return result;
        }

        public async Task<List<TemplateLabelDto>> GetTemplateLabels(
            string templateId,
            [Service] LabelDbContext db)
        {
            var targetTemplate = await db.Templates
                .FirstOrDefaultAsync(t => t.Id.ToString() == templateId || (t.Name != null && t.Name == templateId));

            var targetName = targetTemplate?.Name;
            var targetGuidStr = targetTemplate?.Id.ToString() ?? templateId;

            var allLabels = await db.Labels
                .OrderByDescending(l => l.DateStamp ?? l.DateStampInserted)
                .Take(250)
                .ToListAsync();

            var matchingLabels = allLabels.Where(l =>
            {
                var lblTemplate = l.TemplateId;
                if (string.IsNullOrWhiteSpace(lblTemplate) && !string.IsNullOrWhiteSpace(l.Fields))
                {
                    lblTemplate = ExtractJsonField(l.Fields, "template");
                }

                if (string.IsNullOrWhiteSpace(lblTemplate)) return false;

                return string.Equals(lblTemplate, targetGuidStr, StringComparison.OrdinalIgnoreCase) ||
                       (targetName != null && string.Equals(lblTemplate, targetName, StringComparison.OrdinalIgnoreCase)) ||
                       string.Equals(lblTemplate, templateId, StringComparison.OrdinalIgnoreCase);
            }).ToList();

            var userIds = matchingLabels
                .Select(l => l.UserUpdated ?? l.UserInserted)
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .ToList();

            var users = await db.Users
                .Where(u => userIds.Contains(u.Id.ToString()))
                .ToListAsync();

            var companyIds = users
                .Select(u => u.CompanyId)
                .Where(cid => !string.IsNullOrEmpty(cid))
                .Distinct()
                .ToList();

            var companies = await db.Companies
                .Where(c => companyIds.Contains(c.Id))
                .ToListAsync();

            var userDict = users.ToDictionary(u => u.Id.ToString(), u => u);
            var compDict = companies.ToDictionary(c => c.Id, c => c);

            var result = matchingLabels.Select(l =>
            {
                var userId = l.UserUpdated ?? l.UserInserted ?? "";
                userDict.TryGetValue(userId, out var user);
                Company? company = null;
                if (user?.CompanyId != null)
                {
                    compDict.TryGetValue(user.CompanyId, out company);
                }

                var product = l.Product;
                if (string.IsNullOrWhiteSpace(product) && !string.IsNullOrWhiteSpace(l.Fields))
                {
                    product = ExtractJsonField(l.Fields, "product");
                }

                return new TemplateLabelDto
                {
                    Id = l.Id,
                    LabelId = l.LabelId ?? $"LBL-{l.Id}",
                    Product = product ?? "Standard Label",
                    HostName = l.HostName ?? "Workstation",
                    Status = l.Status ?? 1,
                    Remarks = l.Remarks ?? "",
                    Priority = l.Priority ?? 1,
                    DateStamp = l.DateStamp ?? l.DateStampInserted,
                    UserId = userId,
                    UserName = user != null ? $"{user.FirstName ?? ""} {user.LastName ?? ""}".Trim() : "System",
                    UserEmail = user?.Email ?? "",
                    CompanyName = company?.Name ?? "General",
                    CompanyEmail = company?.Email ?? ""
                };
            }).ToList();

            return result;
        }

        public async Task<MigrationDashboardDto> GetMigrationDashboard(
            [Service] MigrationDbContext migrationDb)
        {
            var migrations = await migrationDb.Migrations.ToListAsync();
            var histories = await migrationDb.MigrationHistories.ToListAsync();
            var schedules = await migrationDb.Schedules.ToListAsync();

            var totalMigrations = migrations.Count;
            var activePipelines = migrations.Count(m =>
                string.Equals(m.Status, "RUNNING", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(m.Status, "IN PROGRESS", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(m.Status, "PROCESSING", StringComparison.OrdinalIgnoreCase));

            var totalSchedules = schedules.Count;

            long totalRecords = histories.Sum(h => (long)(h.TotalRecords ?? 0));
            long totalSuccess = histories.Sum(h => (long)(h.SuccessCount ?? 0));
            long totalError = histories.Sum(h => (long)(h.ErrorCount ?? 0));
            long totalWarning = histories.Sum(h => (long)(h.WarningCount ?? 0));

            int successRate = 100;
            if (totalRecords > 0)
            {
                successRate = (int)Math.Round((double)totalSuccess / totalRecords * 100);
            }
            else if (histories.Count > 0)
            {
                var completedRuns = histories.Count(h =>
                    string.Equals(h.Status, "SUCCESS", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(h.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase));
                successRate = (int)Math.Round((double)completedRuns / histories.Count * 100);
            }

            var failedMigrations = migrations.Count(m =>
                string.Equals(m.Status, "FAILED", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(m.Status, "ERROR", StringComparison.OrdinalIgnoreCase));

            string queueStatus = "HEALTHY";
            var recentFailures = histories.Count(h => string.Equals(h.Status, "FAILED", StringComparison.OrdinalIgnoreCase));
            var highRetries = migrations.Count(m => (m.RetryCount ?? 0) >= 3);
            if (failedMigrations > 2 || recentFailures > 5 || highRetries > 0)
            {
                queueStatus = "CRITICAL";
            }
            else if (failedMigrations > 0 || recentFailures > 0 || (histories.Any() && totalError > 0))
            {
                queueStatus = "WARNING";
            }

            var statusGroups = migrations
                .GroupBy(m => string.IsNullOrWhiteSpace(m.Status) ? "UNKNOWN" : m.Status.ToUpper())
                .Select(g => new MigrationStatusDistributionDto
                {
                    Status = g.Key,
                    Count = g.Count(),
                    Percentage = totalMigrations > 0 ? (int)Math.Round((double)g.Count() / totalMigrations * 100) : 0
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            if (!statusGroups.Any())
            {
                statusGroups.Add(new MigrationStatusDistributionDto { Status = "READY", Count = 0, Percentage = 0 });
            }

            var companyActivity = migrations
                .GroupBy(m => string.IsNullOrWhiteSpace(m.CompanyId) ? "Default" : m.CompanyId)
                .Select(g =>
                {
                    var compId = g.Key;
                    var compHistories = histories.Where(h => h.CompanyId == compId || g.Any(m => m.Id == h.MigrationId)).ToList();
                    return new MigrationCompanyActivityDto
                    {
                        CompanyId = compId,
                        CompanyName = compId,
                        MigrationCount = g.Count(),
                        TotalRecords = compHistories.Sum(h => (long)(h.TotalRecords ?? 0)),
                        SuccessCount = compHistories.Sum(h => (long)(h.SuccessCount ?? 0)),
                        ErrorCount = compHistories.Sum(h => (long)(h.ErrorCount ?? 0))
                    };
                })
                .OrderByDescending(c => c.TotalRecords)
                .ThenByDescending(c => c.MigrationCount)
                .ToList();

            var daysOfWeekOrder = new[]
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday,
                DayOfWeek.Saturday,
                DayOfWeek.Sunday
            };

            var weeklyThroughput = daysOfWeekOrder.Select(day =>
            {
                var dayHistories = histories.Where(h => h.StartTime.HasValue && h.StartTime.Value.DayOfWeek == day).ToList();
                return new MigrationWeeklyThroughputDto
                {
                    Day = day.ToString(),
                    TotalRecords = dayHistories.Sum(h => (long)(h.TotalRecords ?? 0)),
                    SuccessRecords = dayHistories.Sum(h => (long)(h.SuccessCount ?? 0)),
                    ErrorRecords = dayHistories.Sum(h => (long)(h.ErrorCount ?? 0))
                };
            }).ToList();

            var migrationDict = migrations.ToDictionary(m => m.Id, m => m.Name ?? "Untitled Migration");

            var migrationJobs = migrations.Select(m =>
            {
                var jobHistories = histories.Where(h => h.MigrationId == m.Id).OrderByDescending(h => h.StartTime ?? h.DateStamp).ToList();
                var lastHistory = jobHistories.FirstOrDefault();
                return new MigrationJobSummaryDto
                {
                    Id = m.Id.ToString(),
                    Name = m.Name ?? "Migration Job",
                    Status = m.Status ?? "PENDING",
                    LastRunTime = m.LastRunTime ?? lastHistory?.StartTime,
                    RetryCount = m.RetryCount ?? 0,
                    LastError = m.LastError ?? "",
                    Priority = m.Priority ?? 0,
                    CompanyId = m.CompanyId ?? "Default",
                    JsonConfig = m.Json ?? "",
                    TotalRuns = jobHistories.Count,
                    TotalRecords = jobHistories.Sum(h => (long)(h.TotalRecords ?? 0)),
                    SuccessCount = jobHistories.Sum(h => (long)(h.SuccessCount ?? 0)),
                    ErrorCount = jobHistories.Sum(h => (long)(h.ErrorCount ?? 0)),
                    WarningCount = jobHistories.Sum(h => (long)(h.WarningCount ?? 0)),
                    LastDurationSeconds = lastHistory?.DurationSeconds
                };
            })
            .OrderByDescending(x => x.Priority)
            .ThenByDescending(x => x.LastRunTime)
            .ToList();

            var recentHistories = histories
                .OrderByDescending(h => h.StartTime ?? h.DateStamp ?? h.DateStampInserted)
                .Take(50)
                .Select(h => new MigrationHistoryDto
                {
                    Id = h.Id,
                    MigrationId = h.MigrationId.ToString(),
                    MigrationName = migrationDict.TryGetValue(h.MigrationId, out var name) ? name : $"Job-{h.MigrationId.ToString().Substring(0, 8)}",
                    StartTime = h.StartTime,
                    EndTime = h.EndTime,
                    DurationSeconds = h.DurationSeconds,
                    TotalRecords = h.TotalRecords ?? 0,
                    SuccessCount = h.SuccessCount ?? 0,
                    ErrorCount = h.ErrorCount ?? 0,
                    WarningCount = h.WarningCount ?? 0,
                    Status = h.Status ?? "COMPLETED",
                    CompanyId = h.CompanyId ?? "Default",
                    LogFileName = h.LogFileName ?? ""
                })
                .ToList();

            return new MigrationDashboardDto
            {
                TotalMigrations = totalMigrations,
                ActivePipelines = activePipelines,
                TotalRecordsProcessed = totalRecords,
                TotalSuccessRecords = totalSuccess,
                TotalErrorRecords = totalError,
                TotalWarningRecords = totalWarning,
                SuccessRate = successRate,
                FailedMigrations = failedMigrations,
                TotalSchedules = totalSchedules,
                QueueStatus = queueStatus,
                StatusDistribution = statusGroups,
                CompanyActivity = companyActivity,
                WeeklyThroughput = weeklyThroughput,
                Migrations = migrationJobs,
                RecentHistories = recentHistories
            };
        }

        public async Task<List<MigrationHistoryDto>> GetMigrationHistories(
            string migrationId,
            [Service] MigrationDbContext migrationDb)
        {
            if (!Guid.TryParse(migrationId, out var guid))
            {
                return new List<MigrationHistoryDto>();
            }

            var migration = await migrationDb.Migrations.FirstOrDefaultAsync(m => m.Id == guid);
            var migrationName = migration?.Name ?? "Migration Job";

            var histories = await migrationDb.MigrationHistories
                .Where(h => h.MigrationId == guid)
                .OrderByDescending(h => h.StartTime ?? h.DateStamp)
                .Take(100)
                .Select(h => new MigrationHistoryDto
                {
                    Id = h.Id,
                    MigrationId = h.MigrationId.ToString(),
                    MigrationName = migrationName,
                    StartTime = h.StartTime,
                    EndTime = h.EndTime,
                    DurationSeconds = h.DurationSeconds,
                    TotalRecords = h.TotalRecords ?? 0,
                    SuccessCount = h.SuccessCount ?? 0,
                    ErrorCount = h.ErrorCount ?? 0,
                    WarningCount = h.WarningCount ?? 0,
                    Status = h.Status ?? "COMPLETED",
                    CompanyId = h.CompanyId ?? "Default",
                    LogFileName = h.LogFileName ?? ""
                })
                .ToListAsync();

            return histories;
        }

        public async Task<List<MigrationScheduleDto>> GetMigrationSchedules(
            [Service] MigrationDbContext migrationDb)
        {
            var schedules = await migrationDb.Schedules
                .OrderByDescending(s => s.DateStamp ?? s.DateStampInserted)
                .Select(s => new MigrationScheduleDto
                {
                    Id = s.Id.ToString(),
                    Name = s.Name ?? "Schedule",
                    Json = s.Json ?? "",
                    CompanyId = s.CompanyId ?? "Default",
                    DateStamp = s.DateStamp ?? s.DateStampInserted
                })
                .ToListAsync();

            return schedules;
        }
    }
}