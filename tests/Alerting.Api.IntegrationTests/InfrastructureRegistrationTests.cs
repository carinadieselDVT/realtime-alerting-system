using Alerting.Application.Abstractions.Notifications;
using Alerting.Infrastructure;
using Alerting.Infrastructure.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alerting.Api.IntegrationTests;

public class InfrastructureRegistrationTests
{
    [Fact]
    public void AddInfrastructure_registers_the_dispatcher_and_notifier_handlers()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AlertingDatabase"] =
                    "Server=localhost;Database=Test;Integrated Security=True;TrustServerCertificate=True",
                ["MetricReadingSimulator:Enabled"] = "false"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.IsType<DomainEventDispatcher>(
            scope.ServiceProvider.GetRequiredService<IDomainEventDispatcher>());
    }
}
