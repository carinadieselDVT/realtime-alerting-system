namespace Alerting.Infrastructure.Services;

public sealed class MetricReadingSimulatorOptions
{
    public bool Enabled { get; set; }

    public int MinimumIntervalSeconds { get; set; } = 1;

    public int MaximumIntervalSeconds { get; set; } = 2;

    public string[] Sources { get; set; } =
    [
        "api-gateway",
        "payments-db"
    ];
}
