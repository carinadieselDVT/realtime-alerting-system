
namespace Alerting.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}
