using Alerting.Application.Abstractions.Notifications;
using Alerting.Domain.Events;

namespace Alerting.Infrastructure.Notifications.Handlers;

public sealed class AlertRaisedHandler : DomainEventHandler<AlertRaised>
{
    private readonly IAlertNotifier _notifier;

    public AlertRaisedHandler(IAlertNotifier notifier)
    {
        _notifier = notifier;
    }

    protected override Task HandleAsync(
        AlertRaised domainEvent,
        CancellationToken cancellationToken)
    {
        return _notifier.NotifyAlertRaisedAsync(
            domainEvent,
            cancellationToken);
    }
}