using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Alerting.Infrastructure.Persistence;

public sealed class AlertingDbContextFactory
    : IDesignTimeDbContextFactory<AlertingDbContext>
{
    public AlertingDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "ConnectionStrings__AlertingDatabase") ??
            "Server=(localdb)\\mssqllocaldb;Database=RealtimeAlerting;Trusted_Connection=True";

        var options = new DbContextOptionsBuilder<AlertingDbContext>()
            .UseSqlServer(
                connectionString,
                sqlServer => sqlServer.MigrationsAssembly(
                    typeof(AlertingDbContext).Assembly.FullName))
            .Options;

        return new AlertingDbContext(options);
    }
}
