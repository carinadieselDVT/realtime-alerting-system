using Alerting.Domain.Enums;
using Alerting.Domain.ValueObjects;

namespace Alerting.Domain.Events;

public record AlertRaised(
    Guid AlertId,
    Guid AlertRuleId,
    SourceId SourceId,
    MetricType MetricType,
    MetricValue TriggeredValue,
    Threshold Threshold,
    Severity Severity,
    DateTime TriggeredAt) : IDomainEvent
{
    DateTime IDomainEvent.OccurredAt => TriggeredAt;
}