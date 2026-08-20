using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("MG_SCHEDULE", Schema = "public")]
public class MgSchedule
{
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("JSON")]
    public string? Json { get; set; }

    [Column("USERUPDATED")]
    public string? UserUpdated { get; set; }

    [Column("DATESTAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USERINSERTED")]
    public string? UserInserted { get; set; }

    [Column("DATESTAMP_INSERTED")]
    public DateTime? DateStampInserted { get; set; }

    [Column("COMPANY_ID")]
    public string? CompanyId { get; set; }
}
