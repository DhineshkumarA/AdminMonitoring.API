using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("employee_details", Schema = "public")]
public class EmployeeDetail
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string? Name { get; set; }

    [Column("age")]
    public int? Age { get; set; }

    [Column("gender")]
    public string? Gender { get; set; }

    [Column("department")]
    public string? Department { get; set; }

    [Column("salary")]
    public decimal? Salary { get; set; }

    [Column("joining_date")]
    public DateOnly? JoiningDate { get; set; }

    [Column("city")]
    public string? City { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    [Column("status")]
    public string? Status { get; set; }
}
