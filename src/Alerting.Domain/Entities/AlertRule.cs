
using Alerting.Domain.Common;
using Alerting.Domain.Enums;
using Alerting.Domain.Events;
using Alerting.Domain.ValueObjects;

namespace Alerting.Domain.Entities;

public class AlertRule : Entity
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public MetricType MetricType { get; private set; }

    public ComparisonOperator Operator { get; private set; }

    public Threshold Threshold { get; private set; } = null!;

    public Severity Severity { get; private set; }

    public SourceId? SourceFilter { get; private set; }

    public bool IsActive { get; private set; }

    // Required by EF Core
    private AlertRule()
    {
    }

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
        ValidateDetails(
            name,
            metricType,
            comparisonOperator,
            threshold,
            severity);

        var rule = new AlertRule(
            Guid.NewGuid(),
            name.Trim(),
            metricType,
            comparisonOperator,
            threshold,
            severity,
            sourceFilter);

        rule.RaiseDomainEvent(
            new AlertRuleCreated(
                rule.Id,
                rule.Name,
                DateTime.UtcNow));

        return rule;
    }

    public bool Evaluate(MetricReading reading)
    {
        ArgumentNullException.ThrowIfNull(reading);

        if (!IsActive)
            return false;

        if (reading.MetricType != MetricType)
            return false;

        if (SourceFilter is not null &&
            !SourceFilter.Equals(reading.SourceId))
        {
            return false;
        }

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

    public void UpdateDetails(
        string name,
        MetricType metricType,
        ComparisonOperator comparisonOperator,
        Threshold threshold,
        Severity severity,
        SourceId? sourceFilter)
    {
        ValidateDetails(
            name,
            metricType,
            comparisonOperator,
            threshold,
            severity);

        var previousName = Name;

        Name = name.Trim();
        MetricType = metricType;
        Operator = comparisonOperator;
        Threshold = threshold;
        Severity = severity;
        SourceFilter = sourceFilter;

        RaiseDomainEvent(
            new AlertRuleUpdated(
                Id,
                previousName,
                Name,
                DateTime.UtcNow));
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;

        RaiseDomainEvent(
            new AlertRuleStatusChanged(
                Id,
                false,
                DateTime.UtcNow));
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;

        RaiseDomainEvent(
            new AlertRuleStatusChanged(
                Id,
                true,
                DateTime.UtcNow));
    }

    private static void ValidateDetails(
        string name,
        MetricType metricType,
        ComparisonOperator comparisonOperator,
        Threshold threshold,
        Severity severity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Rule name is required.",
                nameof(name));
        }

        if (!Enum.IsDefined(metricType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(metricType),
                metricType,
                "Invalid metric type.");
        }

        if (!Enum.IsDefined(comparisonOperator))
        {
            throw new ArgumentOutOfRangeException(
                nameof(comparisonOperator),
                comparisonOperator,
                "Invalid comparison operator.");
        }

        ArgumentNullException.ThrowIfNull(threshold);

        if (!Enum.IsDefined(severity))
        {
            throw new ArgumentOutOfRangeException(
                nameof(severity),
                severity,
                "Invalid severity.");
        }
    }
}
