using Alerting.Application.Abstractions.Notifications;
using Alerting.Domain.Events;

namespace Alerting.Infrastructure.Notifications;

public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IReadOnlyList<IDomainEventHandler> _handlers;

    public DomainEventDispatcher(IEnumerable<IDomainEventHandler> handlers)
    {
        _handlers = handlers.ToArray();
    }

    public async Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(domainEvents);

        foreach (var domainEvent in domainEvents)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);

            foreach (var handler in _handlers.Where(
                         handler => handler.EventType == domainEvent.GetType()))
            {
                cancellationToken.ThrowIfCancellationRequested();
                await handler.HandleAsync(domainEvent, cancellationToken);
            }
        }
    }
}