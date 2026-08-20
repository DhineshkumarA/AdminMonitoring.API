using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("MG_MIGRATION", Schema = "public")]
public class MgMigration
{
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("STATUS")]
    public string? Status { get; set; }

    [Column("LASTRUNTIME")]
    public DateTime? LastRunTime { get; set; }

    [Column("RETRYCOUNT")]
    public int? RetryCount { get; set; }

    [Column("LASTERROR")]
    public string? LastError { get; set; }

    [Column("PRIORITY")]
    public int? Priority { get; set; }

    [Column("JSON")]
    public string? Json { get; set; }

    [Column("USER_UPDATED")]
    public string? UserUpdated { get; set; }

    [Column("DATE_STAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USER_INSERTED")]
    public string? UserInserted { get; set; }

    [Column("DATESTAMP_INSERTED")]
    public DateTime? DateStampInserted { get; set; }

    [Column("COMPANY_ID")]
    public string? CompanyId { get; set; }
}
