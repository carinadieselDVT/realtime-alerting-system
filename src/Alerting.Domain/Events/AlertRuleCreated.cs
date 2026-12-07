namespace Alerting.Domain.Events;

public record AlertRuleCreated(
    Guid AlertRuleId,
    string Name,
    DateTime OccurredAt) : IDomainEvent;
