
using Alerting.Domain.Events;

namespace Alerting.Application.Abstractions.Notifications;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default);
}
