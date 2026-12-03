
using Alerting.Domain.Common;
using Alerting.Domain.Enums;
using Alerting.Domain.Events;
using Alerting.Domain.ValueObjects;

namespace Alerting.Domain.Entities;

public class Alert : Entity
{
    public Guid Id { get; private set; }

    public Guid AlertRuleId { get; private set; }

    public SourceId SourceId { get; private set; }

    public MetricType MetricType { get; private set; }

    public MetricValue TriggeredValue { get; private set; }

    public Threshold Threshold { get; private set; }

    public Severity Severity { get; private set; }

    public AlertStatus Status { get; private set; }

    public DateTime TriggeredAt { get; private set; }

    public string? AcknowledgedBy { get; private set; }

    public DateTime? AcknowledgedAt { get; private set; }

    public DateTime? ResolvedAt { get; private set; }

    private Alert()
    {
        // Required by EF Core
    }

    private Alert(
        Guid id,
        Guid alertRuleId,
        SourceId sourceId,
        MetricType metricType,
        MetricValue triggeredValue,
        Threshold threshold,
        Severity severity,
        DateTime triggeredAt)
    {
        Id = id;
        AlertRuleId = alertRuleId;
        SourceId = sourceId;
        MetricType = metricType;
        TriggeredValue = triggeredValue;
        Threshold = threshold;
        Severity = severity;
        TriggeredAt = triggeredAt;
        Status = AlertStatus.Open;
    }

    public static Alert Create(
        Guid alertRuleId,
        SourceId sourceId,
        MetricType metricType,
        MetricValue triggeredValue,
        Threshold threshold,
        Severity severity,
        DateTime triggeredAt)
    {
        var alert = new Alert(
            Guid.NewGuid(),
            alertRuleId,
            sourceId,
            metricType,
            triggeredValue,
            threshold,
            severity,
            triggeredAt);

        alert.RaiseDomainEvent(new AlertRaised(
            alert.Id,
            alert.AlertRuleId,
            alert.SourceId,
            alert.MetricType,
            alert.TriggeredValue,
            alert.Threshold,
            alert.Severity,
            alert.TriggeredAt));

        return alert;
    }

    public void Acknowledge(string acknowledgedBy, DateTime acknowledgedAt)
    {
        if (Status != AlertStatus.Open)
        {
            throw new InvalidOperationException(
                "Only open alerts can be acknowledged.");
        }

        if (string.IsNullOrWhiteSpace(acknowledgedBy))
        {
            throw new ArgumentException(
                "Acknowledged by is required.");
        }

        var previousStatus = Status;

        Status = AlertStatus.Acknowledged;
        AcknowledgedBy = acknowledgedBy;
        AcknowledgedAt = acknowledgedAt;

        RaiseDomainEvent(new AlertStatusChanged(
            Id,
            previousStatus,
            Status,
            acknowledgedAt,
            acknowledgedBy));
    }

    public void Resolve(DateTime resolvedAt)
    {
        if (Status != AlertStatus.Acknowledged)
        {
            throw new InvalidOperationException(
                "Only acknowledged alerts can be resolved.");
        }

        var previousStatus = Status;

        Status = AlertStatus.Resolved;
        ResolvedAt = resolvedAt;

        RaiseDomainEvent(new AlertStatusChanged(
            Id,
            previousStatus,
            Status,
            resolvedAt));
    }
}
