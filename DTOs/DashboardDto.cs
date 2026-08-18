namespace AdminMonitoring.API.DTOs
{
    public class DashboardDto
    {
        // Summary
        public int TotalUsers { get; set; }
        public int TotalTemplates { get; set; }
        public int PrintJobs { get; set; }
        public int TotalCategories { get; set; }
        public int TotalCompanies { get; set; }

        // Charts
        public List<UserActivityDto> UserActivity { get; set; } = new();
        public List<CompanyActivityDto> CompanyActivity { get; set; } = new();
        public List<CategoryActivityDto> TemplatesByCategory { get; set; } = new();
        public List<WeeklyActivityDto> WeeklyPrintActivity { get; set; } = new();
    }

    public class CompanyActivityDto
    {
        public string CompanyId { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public int UserCount { get; set; }
        public int PrintJobs { get; set; }
    }

    

    public class UserActivityDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public int Percentage { get; set; }
        public int Templates { get; set; }
        public int PrintJobs { get; set; }
        public string Client { get; set; } = "";

        public List<HourlyActivityDto> HourlyActivity { get; set; } = new();

        public List<UsageEventDto> UsageEvents { get; set; } = new();
    }

    public class HourlyActivityDto
    {
        public string Hour { get; set; } = "";
        public int Count { get; set; }
    }

    public class UsageEventDto
    {
        public string Time { get; set; } = "";
        public string Action { get; set; } = "";
        public string EventDetails { get; set; } = "";
    }

    public class CategoryActivityDto
    {
        public string Category { get; set; } = "";
        public int Count { get; set; }
    }

    public class WeeklyActivityDto
    {
        public string Day { get; set; } = "";
        public int PrintJobs { get; set; }
    }
}