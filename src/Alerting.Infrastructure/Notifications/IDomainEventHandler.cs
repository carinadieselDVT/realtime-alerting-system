using Alerting.Domain.Events;

namespace Alerting.Infrastructure.Notifications;

public interface IDomainEventHandler
{
    Type EventType { get; }

    Task HandleAsync(
        IDomainEvent domainEvent,
        CancellationToken cancellationToken);
}

public abstract class DomainEventHandler<TEvent> : IDomainEventHandler
    where TEvent : IDomainEvent
{
    public Type EventType => typeof(TEvent);

    public Task HandleAsync(
        IDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        if (domainEvent is not TEvent typedEvent)
        {
            throw new ArgumentException(
                $"Expected event of type {typeof(TEvent).Name}.",
                nameof(domainEvent));
        }

        return HandleAsync(typedEvent, cancellationToken);
    }

    protected abstract Task HandleAsync(
        TEvent domainEvent,
        CancellationToken cancellationToken);
}
