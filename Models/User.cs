using System.ComponentModel.DataAnnotations.Schema;

namespace AdminMonitoring.API.Models;

[Table("LD_USERS", Schema = "public")]
public class User
{
    [Column("ID")]
    public long Id { get; set; }

    [Column("FIRST_NAME")]
    public string? FirstName { get; set; }

    [Column("LAST_NAME")]
    public string? LastName { get; set; }

    [Column("EMAIL")]
    public string? Email { get; set; }

    [Column("IS_VERIFIED")]
    public int? IsVerified { get; set; }

    [Column("TEMPLATE_ID")]
    public string? TemplateId { get; set; }

    [Column("LAST_LOGON")]
    public DateTime? LastLogon { get; set; }

    [Column("IS_PUBLIC_USER")]
    public int? IsPublicUser { get; set; }

    [Column("DATE_STAMP")]
    public DateTime? DateStamp { get; set; }

    [Column("USER_UPDATED")]
    public string? UserUpdated { get; set; }

    [Column("PASSWORD_CREATION_DATE")]
    public DateTime? PasswordCreationDate { get; set; }

    [Column("PASSWORD_RESET_DATE")]
    public DateTime? PasswordResetDate { get; set; }

    [Column("COMPANY_ID")]
    public string? CompanyId { get; set; }
}