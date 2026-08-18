using Microsoft.EntityFrameworkCore;
using AdminMonitoring.API.Models;

namespace AdminMonitoring.API.Data;

public class LabelDbContext : DbContext
{
    public LabelDbContext(DbContextOptions<LabelDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Label> Labels => Set<Label>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("LD_USERS", "public");

            entity.Property(u => u.FirstName)
                .IsRequired(false);

            entity.Property(u => u.LastName)
                .IsRequired(false);

            entity.Property(u => u.Email)
                .IsRequired(false);

            entity.Property(u => u.IsVerified)
                .IsRequired(false);

            entity.Property(u => u.IsPublicUser)
                .IsRequired(false);

            entity.Property(u => u.TemplateId)
                .IsRequired(false);

            entity.Property(u => u.LastLogon)
                .IsRequired(false);

            entity.Property(u => u.DateStamp)
                .IsRequired(false);

            entity.Property(u => u.UserUpdated)
                .IsRequired(false);

            entity.Property(u => u.PasswordCreationDate)
                .IsRequired(false);

            entity.Property(u => u.PasswordResetDate)
                .IsRequired(false);

            entity.Property(u => u.CompanyId)
                .IsRequired(false);
        });

        modelBuilder.Entity<Template>()
            .ToTable("LD_TEMPLATES", "public");

        modelBuilder.Entity<Label>()
            .ToTable("LD_LABELS", "public");

        modelBuilder.Entity<Company>()
            .ToTable("LD_COMPANIES", "public");

        modelBuilder.Entity<Category>()
            .ToTable("LD_CATEGORIES", "public");    
        
    }
}