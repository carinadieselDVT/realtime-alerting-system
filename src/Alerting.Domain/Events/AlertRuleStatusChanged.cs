namespace Alerting.Domain.Events;

public record AlertRuleStatusChanged(
    Guid AlertRuleId,
    bool IsActive,
    DateTime OccurredAt) : IDomainEvent;
