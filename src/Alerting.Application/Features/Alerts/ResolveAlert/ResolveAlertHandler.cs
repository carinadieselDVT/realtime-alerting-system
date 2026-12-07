
using Alerting.Application.Abstractions;
using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.Abstractions.Persistence;

namespace Alerting.Application.Features.Alerts.ResolveAlert;

public class ResolveAlertHandler
{
    private readonly IAlertRepository _alertRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly IDomainEventDispatcher _eventDispatcher;

    public ResolveAlertHandler(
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
        ResolveAlertCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.AlertId == Guid.Empty)
            throw new ArgumentException("Alert ID is required.", nameof(command));

        var alert = await _alertRepository.GetByIdAsync(
            command.AlertId,
            cancellationToken);

        if (alert is null)
        {
            throw new KeyNotFoundException(
                $"Alert with ID {command.AlertId} was not found.");
        }

        alert.Resolve(_clock.UtcNow);

        _alertRepository.Update(alert);

        await DomainEventCommit.SaveAndDispatchAsync(
            _unitOfWork,
            _eventDispatcher,
            [alert],
            cancellationToken);
    }
}
