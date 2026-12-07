namespace Alerting.Domain.Events;

public
 record AlertRuleUpdated(
    Guid AlertRuleId,
    string PreviousName,
    string NewName,
    DateTime OccurredAt) : IDomainEvent;
