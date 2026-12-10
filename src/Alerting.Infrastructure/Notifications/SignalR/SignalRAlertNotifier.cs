using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.DTOs;
using Alerting.Domain.Events;
using Microsoft.AspNetCore.SignalR;

namespace Alerting.Infrastructure.Notifications.SignalR;

public sealed class SignalRAlertNotifier : IAlertNotifier
{
    private readonly IHubContext<AlertHub> _hubContext;

    public SignalRAlertNotifier(IHubContext<AlertHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyAlertRaisedAsync(
        AlertRaised domainEvent,
        CancellationToken cancellationToken = default)
    {
        var alert = new AlertDto(
            domainEvent.AlertId,
            domainEvent.AlertRuleId,
            domainEvent.SourceId.Value,
            domainEvent.MetricType.ToString(),
            domainEvent.TriggeredValue.Value,
            domainEvent.Threshold.Value,
            domainEvent.Severity.ToString(),
            "Open",
            domainEvent.TriggeredAt,
            null,
            null,
            null);

        return _hubContext.Clients.All.SendAsync(
            "AlertRaised",
            alert,
            cancellationToken);
    }

    public Task NotifyAlertStatusChangedAsync(
        AlertStatusChanged domainEvent,
        CancellationToken cancellationToken = default)
    {
        var statusChange = new AlertStatusChangedMessage(
            domainEvent.AlertId,
            domainEvent.PreviousStatus.ToString(),
            domainEvent.NewStatus.ToString(),
            domainEvent.ChangedAt,
            domainEvent.ChangedBy);

        return _hubContext.Clients.All.SendAsync(
            "AlertStatusChanged",
            statusChange,
            cancellationToken);
    }

    public sealed record AlertStatusChangedMessage(
        Guid AlertId,
        string PreviousStatus,
        string NewStatus,
        DateTime ChangedAt,
        string? ChangedBy);
}