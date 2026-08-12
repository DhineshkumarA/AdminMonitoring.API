using AdminMonitoring.API.DTOs;

namespace AdminMonitoring.API.GraphQL
{
    public class Query
    {
        public DashboardDto GetDashboard()
        {
            return new DashboardDto
            {
                // =========================
                // SUMMARY
                // =========================

                TotalUsers = 128,
                TotalTemplates = 356,
                PrintJobs = 12450,
                DataImports = 84,
                FailedImports = 7,

                // =========================
                // USER ACTIVITY
                // =========================

                UserActivity = new List<UserActivityDto>
                {
                    new UserActivityDto
                    {
                        Id = 1,
                        Name = "Dhinesh",
                        Percentage = 45,
                        Templates = 15,
                        PrintJobs = 920,
                        Client = "Tech Solutions Ltd",

                        HourlyActivity = new List<HourlyActivityDto>
                        {
                            new() { Hour = "08:00", Count = 1 },
                            new() { Hour = "09:00", Count = 3 },
                            new() { Hour = "10:00", Count = 5 },
                            new() { Hour = "11:00", Count = 2 },
                            new() { Hour = "12:00", Count = 8 },
                            new() { Hour = "13:00", Count = 6 },
                            new() { Hour = "14:00", Count = 4 }
                        },
                        UsageEvents = new List<UsageEventDto>
                        {
                            new()
                            {
                                Time = "08:35:10",
                                Action = "CREATE TEMPLATE",
                                EventDetails = "{ \"name\": \"Pallet Tag 400\", \"dimensions\": \"6x8\" }"
                            },

                            new()
                            {
                                Time = "09:50:44",
                                Action = "EXPORT_PRINT",
                                EventDetails = "{ \"format\": \"ZPL\", \"copies\": 500 }"
                            },

                            new()
                            {
                                Time = "11:25:18",
                                Action = "UPDATE TEMPLATE",
                                EventDetails = "{ \"templateId\": 15, \"field\": \"barcode\" }"
                            }
                        }
                    },

                    new UserActivityDto
                    {
                        Id = 2,
                        Name = "Arun",
                        Percentage = 30,
                        Templates = 12,
                        PrintJobs = 780,
                        Client = "ABC Manufacturing",

                        HourlyActivity = new List<HourlyActivityDto>
                        {
                            new() { Hour = "08:00", Count = 2 },
                            new() { Hour = "09:00", Count = 3 },
                            new() { Hour = "10:00", Count = 5 },
                            new() { Hour = "11:00", Count = 3 },
                            new() { Hour = "12:00", Count = 3 },
                            new() { Hour = "13:00", Count = 1 },
                            new() { Hour = "14:00", Count = 4 }
                        },

                        UsageEvents = new List<UsageEventDto>
                        {
                            new()
                            {
                                Time = "08:55:10",
                                Action = "CREATE TEMPLATE",
                                EventDetails = "{ \"name\": \"Pallet Tag 400\", \"dimensions\": \"6x8\" }"
                            },

                            new()
                            {
                                Time = "09:50:44",
                                Action = "EXPORT_PRINT",
                                EventDetails = "{ \"format\": \"ZPL\", \"copies\": 500 }"
                            },

                            new()
                            {
                                Time = "11:25:18",
                                Action = "UPDATE TEMPLATE",
                                EventDetails = "{ \"templateId\": 15, \"field\": \"barcode\" }"
                            }
                        }
                    },

                    new UserActivityDto
                    {
                        Id = 3,
                        Name = "John",
                        Percentage = 25,
                        Templates = 10,
                        PrintJobs = 640,
                        Client = "Global Logistics Corp",

                        HourlyActivity = new List<HourlyActivityDto>
                        {
                            new() { Hour = "08:00", Count = 4 },
                            new() { Hour = "09:00", Count = 3 },
                            new() { Hour = "10:00", Count = 5 },
                            new() { Hour = "11:00", Count = 1 },
                            new() { Hour = "12:00", Count = 5 },
                            new() { Hour = "13:00", Count = 2 },
                            new() { Hour = "14:00", Count = 3 }
                        },
                        UsageEvents = new List<UsageEventDto>
                        {
                            new()
                            {
                                Time = "09:45:10",
                                Action = "CREATE TEMPLATE",
                                EventDetails = "{ \"name\": \"Pallet Tag 400\", \"dimensions\": \"6x8\" }"
                            },

                            new()
                            {
                                Time = "09:50:44",
                                Action = "EXPORT_PRINT",
                                EventDetails = "{ \"format\": \"ZPL\", \"copies\": 500 }"
                            },

                            new()
                            {
                                Time = "11:25:18",
                                Action = "UPDATE TEMPLATE",
                                EventDetails = "{ \"templateId\": 15, \"field\": \"barcode\" }"
                            }
                        }
                    }
                },

                // =========================
                // TEMPLATES BY CATEGORY
                // =========================

                TemplatesByCategory = new List<CategoryActivityDto>
                {
                    new CategoryActivityDto
                    {
                        Category = "Invoice",
                        Count = 45
                    },

                    new CategoryActivityDto
                    {
                        Category = "Product",
                        Count = 22
                    },

                    new CategoryActivityDto
                    {
                        Category = "Shipping",
                        Count = 18
                    },

                    new CategoryActivityDto
                    {
                        Category = "Barcode",
                        Count = 12
                    },

                    new CategoryActivityDto
                    {
                        Category = "Asset Tag",
                        Count = 8
                    }
                },

                // =========================
                // WEEKLY PRINT ACTIVITY
                // =========================


                WeeklyPrintActivity = new List<WeeklyActivityDto>
                {
                    new WeeklyActivityDto
                    {
                        Day = "Mon",
                        PrintJobs = 720
                    },

                    new WeeklyActivityDto
                    {
                        Day = "Tue",
                        PrintJobs = 880
                    },

                    new WeeklyActivityDto
                    {
                        Day = "Wed",
                        PrintJobs = 1200
                    },

                    new WeeklyActivityDto
                    {
                        Day = "Thu",
                        PrintJobs = 1450
                    },

                    new WeeklyActivityDto
                    {
                        Day = "Fri",
                        PrintJobs = 980
                    },

                    new WeeklyActivityDto
                    {
                        Day = "Sat",
                        PrintJobs = 420
                    },

                    new WeeklyActivityDto
                    {
                        Day = "Sun",
                        PrintJobs = 300
                    }
                }
            };
        }
    }
}