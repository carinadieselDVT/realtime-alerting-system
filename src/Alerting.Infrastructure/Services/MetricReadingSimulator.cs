using Alerting.Application.Features.Readings.ProcessMetricReading;
using Alerting.Domain.Enums;
using Alerting.Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Alerting.Infrastructure.Services;

public sealed class MetricReadingSimulator : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<MetricReadingSimulatorOptions> _options;
    private readonly ILogger<MetricReadingSimulator> _logger;

    public MetricReadingSimulator(
        IServiceScopeFactory scopeFactory,
        IOptions<MetricReadingSimulatorOptions> options,
        ILogger<MetricReadingSimulator> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var options = _options.Value;

        if (!options.Enabled)
        {
            _logger.LogInformation("Metric reading simulator is disabled.");
            return;
        }

        if (options.Sources.Length == 0)
        {
            throw new InvalidOperationException(
                "The metric reading simulator requires at least one source.");
        }

        _logger.LogInformation("Metric reading simulator started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var reading = CreateRandomReading(options.Sources);

            await using var scope = _scopeFactory.CreateAsyncScope();
            var handler = scope.ServiceProvider
                .GetRequiredService<ProcessMetricReadingHandler>();

            await handler.HandleAsync(
                new ProcessMetricReadingCommand(reading),
                stoppingToken);

            var intervalSeconds = Random.Shared.Next(
                options.MinimumIntervalSeconds,
                options.MaximumIntervalSeconds + 1);

            await Task.Delay(
                TimeSpan.FromSeconds(intervalSeconds),
                stoppingToken);
        }
    }

    private static MetricReading CreateRandomReading(string[] sources)
    {
        var metricType = Random.Shared.GetItems(
            Enum.GetValues<MetricType>(),
            1)[0];

        var maximumValue = metricType == MetricType.Latency ? 1000 : 100;
        var value = Random.Shared.NextDouble() * maximumValue;
        var source = sources[Random.Shared.Next(sources.Length)];

        return MetricReading.Create(
            SourceId.Create(source),
            metricType,
            MetricValue.Create(value),
            DateTime.UtcNow);
    }
}
