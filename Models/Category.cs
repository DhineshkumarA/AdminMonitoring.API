using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("LD_CATEGORIES", Schema = "public")]
public class Category
{
    [Column("ID")]
    public int Id { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("COMPANY_ID")]
    public string? CompanyId { get; set; }
}