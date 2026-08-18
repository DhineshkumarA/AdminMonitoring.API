using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("LD_COMPANIES", Schema = "public")]
public class Company
{
    [Column("ID")]
    public string Id { get; set; } = string.Empty;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DETAILS")]
    public string? Details { get; set; }

    [Column("EMAIL")]
    public string? Email { get; set; }
}