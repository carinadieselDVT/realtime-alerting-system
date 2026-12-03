using Alerting.Domain.Enums;

namespace Alerting.Domain.Events;

public record AlertStatusChanged(
    Guid AlertId,
    AlertStatus PreviousStatus,
    AlertStatus NewStatus,
    DateTime ChangedAt,
    string? ChangedBy = null) : IDomainEvent
{
    DateTime IDomainEvent.OccurredAt => ChangedAt;
}
