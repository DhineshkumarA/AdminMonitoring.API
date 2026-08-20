using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("MG_SETTINGS", Schema = "public")]
public class MgSetting
{
    [Column("ID")]
    public long Id { get; set; }

    [Column("APPLICATION")]
    public string? Application { get; set; }

    [Column("PARENT")]
    public string? Parent { get; set; }

    [Column("SUB_PARENT")]
    public string? SubParent { get; set; }

    [Column("KEY")]
    public string? Key { get; set; }

    [Column("VALUE")]
    public string? Value { get; set; }

    [Column("DEFAULT")]
    public string? Default { get; set; }

    [Column("ORDER")]
    public int? Order { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("COMPANY_ID")]
    public string? CompanyId { get; set; }

    [Column("DATE_STAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USER_UPDATED")]
    public string? UserUpdated { get; set; }

    [Column("DATESTAMP_INSERTED")]
    public DateTime? DateStampInserted { get; set; }

    [Column("USER_INSERTED")]
    public string? UserInserted { get; set; }
}
