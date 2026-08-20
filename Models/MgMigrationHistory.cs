using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("MG_MIGRATION_HISTORY", Schema = "public")]
public class MgMigrationHistory
{
    [Column("ID")]
    public long Id { get; set; }

    [Column("MIGRATION_ID")]
    public Guid MigrationId { get; set; }

    [Column("START_TIME")]
    public DateTime? StartTime { get; set; }

    [Column("END_TIME")]
    public DateTime? EndTime { get; set; }

    [Column("DURATION_SECONDS")]
    public int? DurationSeconds { get; set; }

    [Column("TOTAL_RECORDS")]
    public int? TotalRecords { get; set; }

    [Column("SUCCESS_COUNT")]
    public int? SuccessCount { get; set; }

    [Column("ERROR_COUNT")]
    public int? ErrorCount { get; set; }

    [Column("WARNING_COUNT")]
    public int? WarningCount { get; set; }

    [Column("USER_UPDATED")]
    public string? UserUpdated { get; set; }

    [Column("DATE_STAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USER_INSERTED")]
    public string? UserInserted { get; set; }

    [Column("DATESTAMP_INSERTED")]
    public DateTime? DateStampInserted { get; set; }

    [Column("STATUS")]
    public string? Status { get; set; }

    [Column("COMPANY_ID")]
    public string? CompanyId { get; set; }

    [Column("LOG_FILE_NAME")]
    public string? LogFileName { get; set; }
}
