using Alerting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Alerting.Api.IntegrationTests;

public class AlertingDbContextModelTests
{
    [Fact]
    public void Can_build_the_persistence_model()
    {
        var options = new DbContextOptionsBuilder<AlertingDbContext>()
            .UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=ModelValidationOnly;Trusted_Connection=True")
            .Options;

        using var context = new AlertingDbContext(options);

        var model = context.Model;

        Assert.NotNull(model.FindEntityType(typeof(Alerting.Domain.Entities.Alert)));
        Assert.NotNull(model.FindEntityType(typeof(Alerting.Domain.Entities.AlertRule)));
    }
}
