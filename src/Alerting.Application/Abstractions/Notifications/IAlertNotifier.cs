using Alerting.Domain.Events;

namespace Alerting.Application.Abstractions.Notifications;

public interface IAlertNotifier
{
    Task NotifyAlertRaisedAsync(
        AlertRaised domainEvent,
        CancellationToken cancellationToken = default);

    Task NotifyAlertStatusChangedAsync(
        AlertStatusChanged domainEvent,
        CancellationToken cancellationToken = default);
}
