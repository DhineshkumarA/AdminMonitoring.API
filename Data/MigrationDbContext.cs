using Microsoft.EntityFrameworkCore;
using AdminMonitoring.API.Models;

namespace AdminMonitoring.API.Data;

public class MigrationDbContext : DbContext
{
    public MigrationDbContext(DbContextOptions<MigrationDbContext> options)
        : base(options)
    {
    }

    public DbSet<MgMigration> Migrations => Set<MgMigration>();
    public DbSet<MgMigrationHistory> MigrationHistories => Set<MgMigrationHistory>();
    public DbSet<MgSchedule> Schedules => Set<MgSchedule>();
    public DbSet<MgSetting> Settings => Set<MgSetting>();
    public DbSet<EmployeeDetail> EmployeeDetails => Set<EmployeeDetail>();
    public DbSet<ImportHistory> ImportHistories => Set<ImportHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MgMigration>().ToTable("MG_MIGRATION", "public");
        modelBuilder.Entity<MgMigrationHistory>().ToTable("MG_MIGRATION_HISTORY", "public");
        modelBuilder.Entity<MgSchedule>().ToTable("MG_SCHEDULE", "public");
        modelBuilder.Entity<MgSetting>().ToTable("MG_SETTINGS", "public");
        modelBuilder.Entity<EmployeeDetail>().ToTable("employee_details", "public");
    }
}