using Alerting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alerting.Infrastructure.Persistence;

public class AlertingDbContext : DbContext
{
    public AlertingDbContext(DbContextOptions<AlertingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Alert> Alerts => Set<Alert>();

    public DbSet<AlertRule> AlertRules => Set<AlertRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AlertingDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
