
using Alerting.Domain.Common;
using Alerting.Domain.Enums;
using Alerting.Domain.ValueObjects;

namespace Alerting.Domain.Entities;

public class AlertRule : Entity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public MetricType MetricType { get; private set; }
    public ComparisonOperator Operator { get; private set; }
    public Threshold Threshold { get; private set; }
    public Severity Severity { get; private set; }
    public SourceId? SourceFilter { get; private set; }
    public bool IsActive { get; private set; }

    private AlertRule(
        Guid id,
        string name,
        MetricType metricType,
        ComparisonOperator comparisonOperator,
        Threshold threshold,
        Severity severity,
        SourceId? sourceFilter)
    {
        Id = id;
        Name = name;
        MetricType = metricType;
        Operator = comparisonOperator;
        Threshold = threshold;
        Severity = severity;
        SourceFilter = sourceFilter;
        IsActive = true;
    }

    public static AlertRule Create(
        string name,
        MetricType metricType,
        ComparisonOperator comparisonOperator,
        Threshold threshold,
        Severity severity,
        SourceId? sourceFilter = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Rule name is required.");

        ArgumentNullException.ThrowIfNull(threshold);

        if (!Enum.IsDefined(metricType))
            throw new ArgumentOutOfRangeException(
                nameof(metricType),
                metricType,
                "Unsupported metric type.");

        if (!Enum.IsDefined(comparisonOperator))
            throw new ArgumentOutOfRangeException(
                nameof(comparisonOperator),
                comparisonOperator,
                "Unsupported comparison operator.");

        if (!Enum.IsDefined(severity))
            throw new ArgumentOutOfRangeException(
                nameof(severity),
                severity,
                "Unsupported severity.");

        return new AlertRule(
            Guid.NewGuid(),
            name,
            metricType,
            comparisonOperator,
            threshold,
            severity,
            sourceFilter);
    }

    public bool Evaluate(MetricReading reading)
    {
        ArgumentNullException.ThrowIfNull(reading);

        if (!IsActive)
            return false;

        if (reading.MetricType != MetricType)
            return false;

        if (SourceFilter != null &&
            !SourceFilter.Equals(reading.SourceId))
            return false;

        return Operator switch
        {
            ComparisonOperator.GreaterThan =>
                reading.Value.Value > Threshold.Value,

            ComparisonOperator.LessThan =>
                reading.Value.Value < Threshold.Value,

            _ => throw new InvalidOperationException(
                "Unsupported comparison operator.")
        };
    }
    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
