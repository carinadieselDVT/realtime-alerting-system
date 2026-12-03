namespace Alerting.Domain.Events;

public record AlertAcknowledged(
    Guid AlertId,
    string AcknowledgedBy,
    DateTime AcknowledgedAt) : IDomainEvent
{
    DateTime IDomainEvent.OccurredAt => AcknowledgedAt;
}