namespace AdminMonitoring.API.DTOs
{
    public class MigrationDashboardDto
    {
        // Summary KPIs
        public int TotalMigrations { get; set; }
        public int ActivePipelines { get; set; }
        public long TotalRecordsProcessed { get; set; }
        public long TotalSuccessRecords { get; set; }
        public long TotalErrorRecords { get; set; }
        public long TotalWarningRecords { get; set; }
        public int SuccessRate { get; set; }
        public int FailedMigrations { get; set; }
        public int TotalSchedules { get; set; }
        public string QueueStatus { get; set; } = "HEALTHY";

        // Charts & Breakdowns
        public List<MigrationStatusDistributionDto> StatusDistribution { get; set; } = new();
        public List<MigrationCompanyActivityDto> CompanyActivity { get; set; } = new();
        public List<MigrationWeeklyThroughputDto> WeeklyThroughput { get; set; } = new();

        // Jobs & Recent Runs
        public List<MigrationJobSummaryDto> Migrations { get; set; } = new();
        public List<MigrationHistoryDto> RecentHistories { get; set; } = new();
    }

    public class MigrationStatusDistributionDto
    {
        public string Status { get; set; } = "";
        public int Count { get; set; }
        public int Percentage { get; set; }
    }

    public class MigrationCompanyActivityDto
    {
        public string CompanyId { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public int MigrationCount { get; set; }
        public long TotalRecords { get; set; }
        public long SuccessCount { get; set; }
        public long ErrorCount { get; set; }
    }

    public class MigrationWeeklyThroughputDto
    {
        public string Day { get; set; } = "";
        public long TotalRecords { get; set; }
        public long SuccessRecords { get; set; }
        public long ErrorRecords { get; set; }
    }

    public class MigrationJobSummaryDto
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Status { get; set; } = "PENDING";
        public DateTime? LastRunTime { get; set; }
        public int RetryCount { get; set; }
        public string LastError { get; set; } = "";
        public int Priority { get; set; }
        public string CompanyId { get; set; } = "";
        public string JsonConfig { get; set; } = "";
        public int TotalRuns { get; set; }
        public long TotalRecords { get; set; }
        public long SuccessCount { get; set; }
        public long ErrorCount { get; set; }
        public long WarningCount { get; set; }
        public int? LastDurationSeconds { get; set; }
    }

    public class MigrationHistoryDto
    {
        public long Id { get; set; }
        public string MigrationId { get; set; } = "";
        public string MigrationName { get; set; } = "";
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationSeconds { get; set; }
        public int TotalRecords { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public int WarningCount { get; set; }
        public string Status { get; set; } = "";
        public string CompanyId { get; set; } = "";
        public string LogFileName { get; set; } = "";
    }

    public class MigrationScheduleDto
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Json { get; set; } = "";
        public string CompanyId { get; set; } = "";
        public DateTime? DateStamp { get; set; }
    }
}
