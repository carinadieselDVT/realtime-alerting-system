using Alerting.Application.Abstractions;
using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.Abstractions.Persistence;
using Alerting.Infrastructure.Notifications;
using Alerting.Infrastructure.Notifications.Handlers;
using Alerting.Infrastructure.Notifications.SignalR;
using Alerting.Infrastructure.Persistence;
using Alerting.Infrastructure.Persistence.Repositories;
using Alerting.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Alerting.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString =
            configuration.GetConnectionString("AlertingDatabase");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'AlertingDatabase' is not configured.");
        }

        services.AddDbContext<AlertingDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAlertRepository, AlertRepository>();
        services.AddScoped<IAlertRuleRepository, AlertRuleRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IClock, SystemClock>();

        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IDomainEventHandler, AlertRaisedHandler>();
        services.AddScoped<IDomainEventHandler, AlertStatusChangedHandler>();
        services.AddScoped<IAlertNotifier, SignalRAlertNotifier>();
        services.AddSignalR();

        services.AddOptions<MetricReadingSimulatorOptions>()
            .Bind(configuration.GetSection("MetricReadingSimulator"))
            .Validate(
                options =>
                    options.MinimumIntervalSeconds >= 1 &&
                    options.MaximumIntervalSeconds >=
                    options.MinimumIntervalSeconds,
                "Simulator interval settings must be positive and ordered.")
            .Validate(
                options => options.Sources is { Length: > 0 } &&
                           options.Sources.All(
                               source => !string.IsNullOrWhiteSpace(source)),
                "The metric reading simulator requires non-empty sources.")
            .ValidateOnStart();

        services.AddHostedService<MetricReadingSimulator>();

        return services;
    }
}
