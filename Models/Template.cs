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

    [Column("DATE_STAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USER_UPDATED")]
    public string? UserUpdated { get; set; }
}