using Alerting.Domain.Enums;

namespace Alerting.Domain.ValueObjects;

public record MetricReading
{
    public SourceId SourceId { get; }
    public MetricType MetricType { get; }
    public MetricValue Value { get; }
    public DateTime Timestamp { get; }

    private MetricReading(
        SourceId sourceId,
        MetricType metricType,
        MetricValue value,
        DateTime timestamp)
    {
        SourceId = sourceId;
        MetricType = metricType;
        Value = value;
        Timestamp = timestamp;
    }

    public static MetricReading Create(
        SourceId sourceId,
        MetricType metricType,
        MetricValue value,
        DateTime timestamp)
    {
        ArgumentNullException.ThrowIfNull(sourceId);
        ArgumentNullException.ThrowIfNull(value);

        if (!Enum.IsDefined(metricType))
            throw new ArgumentOutOfRangeException(
                nameof(metricType),
                metricType,
                "Unsupported metric type.");

        if (timestamp == default)
            throw new ArgumentOutOfRangeException(
                nameof(timestamp),
                "Timestamp is required.");

        return new MetricReading(
            sourceId,
            metricType,
            value,
            timestamp);
    }
}