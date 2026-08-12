using Microsoft.EntityFrameworkCore;
using AdminMonitoring.API.Models;

namespace AdminMonitoring.API.Data;

public class MigrationDbContext : DbContext
{
    public MigrationDbContext(DbContextOptions<MigrationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ImportHistory> ImportHistories => Set<ImportHistory>();
}