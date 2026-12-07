namespace Alerting.Domain.Events;

public record AlertResolved(
    Guid AlertId,
    DateTime ResolvedAt) : IDomainEvent
{
    DateTime IDomainEvent.OccurredAt => ResolvedAt;
}