
using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.Abstractions.Persistence;
using Alerting.Domain.Entities;

namespace Alerting.Application.Features.Readings.ProcessMetricReading;

public class ProcessMetricReadingHandler
{
    private readonly IAlertRuleRepository _alertRuleRepository;
    private readonly IAlertRepository _alertRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _eventDispatcher;

    public ProcessMetricReadingHandler(
        IAlertRuleRepository alertRuleRepository,
        IAlertRepository alertRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher)
    {
        _alertRuleRepository = alertRuleRepository;
        _alertRepository = alertRepository;
        _unitOfWork = unitOfWork;
        _eventDispatcher = eventDispatcher;
    }

    public async Task HandleAsync(
        ProcessMetricReadingCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var reading = command.Reading;
        ArgumentNullException.ThrowIfNull(reading);

        var rules = await _alertRuleRepository.GetActiveRulesAsync(
            cancellationToken);

        var createdAlerts = new List<Alert>();

        foreach (var rule in rules)
        {
            var breached = rule.Evaluate(reading);

            if (!breached)
            {
                continue;
            }

            var duplicateExists =
                await _alertRepository.ExistsOpenAlertAsync(
                    rule.Id,
                    reading.SourceId,
                    cancellationToken);

            if (duplicateExists)
            {
                continue;
            }

            var alert = Alert.Create(
                rule.Id,
                reading.SourceId,
                reading.MetricType,
                reading.Value,
                rule.Threshold,
                rule.Severity,
                reading.Timestamp);

            await _alertRepository.AddAsync(
                alert,
                cancellationToken);

            createdAlerts.Add(alert);
        }

        if (createdAlerts.Count == 0)
        {
            return;
        }

        await DomainEventCommit.SaveAndDispatchAsync(
            _unitOfWork,
            _eventDispatcher,
            createdAlerts,
            cancellationToken);
    }
}
