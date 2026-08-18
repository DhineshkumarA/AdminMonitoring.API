using AdminMonitoring.API.Data;
using AdminMonitoring.API.DTOs;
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
            .GroupBy(x => x.category != null
                ? x.category.Name
                : "Uncategorized")
            .Select(g => new CategoryActivityDto
            {
                Category = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        var weeklyPrintActivity = await db.Labels
            .Where(l => l.DateStamp.HasValue)
            .GroupBy(l => l.DateStamp!.Value.DayOfWeek)
            .Select(g => new WeeklyActivityDto
            {
                Day = g.Key.ToString(),
                PrintJobs = g.Count()
            })
            .ToListAsync();

        return new DashboardDto
        {
                TotalUsers = totalUsers,
                TotalTemplates = totalTemplates,
                PrintJobs = printJobs,
                TotalCategories = totalCategories,
                TotalCompanies = totalCompanies,

                // =========================
                // USER ACTIVITY
                // =========================

                UserActivity = userActivity,

                CompanyActivity = companyActivity,

                // We will replace these with DB data next
                TemplatesByCategory = templatesByCategory,

                WeeklyPrintActivity = weeklyPrintActivity,

                // =========================
                // TEMPLATES BY CATEGORY
                // =========================

                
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
    }
}