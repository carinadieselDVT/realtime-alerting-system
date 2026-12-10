using Alerting.Application.Abstractions.Notifications;
using Alerting.Domain.Events;

namespace Alerting.Infrastructure.Notifications.Handlers;

public sealed class AlertStatusChangedHandler
    : DomainEventHandler<AlertStatusChanged>
{
    private readonly IAlertNotifier _notifier;

    public AlertStatusChangedHandler(IAlertNotifier notifier)
    {
        _notifier = notifier;
    }

    protected override Task HandleAsync(
        AlertStatusChanged domainEvent,
        CancellationToken cancellationToken)
    {
        return _notifier.NotifyAlertStatusChangedAsync(
            domainEvent,
            cancellationToken);
    }
}