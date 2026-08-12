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
}