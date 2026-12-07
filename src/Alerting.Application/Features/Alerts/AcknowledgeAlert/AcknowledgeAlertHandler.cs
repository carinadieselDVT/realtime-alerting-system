
using Alerting.Application.Abstractions;
using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.Abstractions.Persistence;

namespace Alerting.Application.Features.Alerts.AcknowledgeAlert;

public class AcknowledgeAlertHandler
{
    private readonly IAlertRepository _alertRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly IDomainEventDispatcher _eventDispatcher;

    public AcknowledgeAlertHandler(
        IAlertRepository alertRepository,
        IUnitOfWork unitOfWork,
        IClock clock,
        IDomainEventDispatcher eventDispatcher)
    {
        _alertRepository = alertRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _eventDispatcher = eventDispatcher;
    }

    public async Task HandleAsync(
        AcknowledgeAlertCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.AlertId == Guid.Empty)
            throw new ArgumentException("Alert ID is required.", nameof(command));

        if (string.IsNullOrWhiteSpace(command.AcknowledgedBy))
            throw new ArgumentException(
                "Acknowledged by is required.",
                nameof(command));

        var alert = await _alertRepository.GetByIdAsync(
            command.AlertId,
            cancellationToken);

        if (alert is null)
        {
            throw new KeyNotFoundException(
                $"Alert with ID {command.AlertId} was not found.");
        }

        alert.Acknowledge(
            command.AcknowledgedBy,
            _clock.UtcNow);

        _alertRepository.Update(alert);

        await DomainEventCommit.SaveAndDispatchAsync(
            _unitOfWork,
            _eventDispatcher,
            [alert],
            cancellationToken);
    }
}
