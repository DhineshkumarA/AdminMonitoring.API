using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("LD_TEMPLATES", Schema = "public")]
public class Template
{
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("CATEGORY_ID")]
    public int CategoryId { get; set; }

    [Column("UNIT")]
    public string? Unit { get; set; }

    [Column("PAPER_SIZE")]
    public string? PaperSize { get; set; }

    [Column("STABLE")]
    public int? Stable { get; set; }

    [Column("VERSION")]
    public decimal? Version { get; set; }

    [Column("WIDTH")]
    public int? Width { get; set; }

    [Column("HEIGHT")]
    public int? Height { get; set; }

    [Column("ORIENTATION")]
    public string? Orientation { get; set; }

    [Column("LOCK_TEMPLATE")]
    public int? LockTemplate { get; set; }

    [Column("DATE_STAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USER_UPDATED")]
    public string? UserUpdated { get; set; }

    [Column("DATE_STAMP_INSERTED")]
    public DateTime? DateStampInserted { get; set; }

    [Column("USER_INSERTED")]
    public string? UserInserted { get; set; }
}