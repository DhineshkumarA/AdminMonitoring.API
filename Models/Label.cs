using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("LD_LABELS", Schema = "public")]
public class Label
{
    [Column("ID")]
    public long Id { get; set; }

    [Column("LABEL_ID")]
    public string? LabelId { get; set; }

    [Column("PRODUCT")]
    public string? Product { get; set; }

    [Column("TEMPLATE_ID")]
    public string? TemplateId { get; set; }

    [Column("HOST_NAME")]
    public string? HostName { get; set; }

    [Column("LANGUAGE")]
    public string? Language { get; set; }

    [Column("STATUS")]
    public int? Status { get; set; }

    [Column("REMARKS")]
    public string? Remarks { get; set; }

    [Column("PRIORITY")]
    public int? Priority { get; set; }

    [Column("DATE_STAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USER_UPDATED")]
    public string? UserUpdated { get; set; }

    [Column("DATE_STAMP_INSERTED")]
    public DateTime? DateStampInserted { get; set; }

    [Column("USER_INSERTED")]
    public string? UserInserted { get; set; }

    [Column("FIELDS", TypeName = "jsonb")]
    public string? Fields { get; set; }
}