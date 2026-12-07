
using Alerting.Application.Abstractions.Persistence;
using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.DTOs;
using Alerting.Domain.Enums;
using Alerting.Domain.Entities;
using Alerting.Domain.ValueObjects;

namespace Alerting.Application.Features.AlertRules.CreateAlertRule;

public class CreateAlertRuleHandler
{
    private readonly IAlertRuleRepository _ruleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _eventDispatcher;

    public CreateAlertRuleHandler(
        IAlertRuleRepository ruleRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher)
    {
        _ruleRepository = ruleRepository;
        _unitOfWork = unitOfWork;
        _eventDispatcher = eventDispatcher;
    }

    public async Task<AlertRuleDto> HandleAsync(
        CreateAlertRuleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Rule name is required.", nameof(command));

        if (!Enum.IsDefined(command.MetricType))
            throw new ArgumentOutOfRangeException(nameof(command), "Invalid metric type.");

        if (!Enum.IsDefined(command.Operator))
            throw new ArgumentOutOfRangeException(nameof(command), "Invalid comparison operator.");

        if (string.IsNullOrWhiteSpace(command.Severity))
            throw new ArgumentException("Severity is required.", nameof(command));

        var severity = command.Severity.Trim().ToLowerInvariant() switch
        {
            "low" => Severity.Low,
            "medium" => Severity.Medium,
            "high" => Severity.High,
            "critical" => Severity.Critical,
            _ => throw new ArgumentException("Invalid severity.")
        };

        SourceId? sourceFilter = string.IsNullOrWhiteSpace(command.SourceFilter)
            ? null
            : SourceId.Create(command.SourceFilter);

        var threshold = Threshold.Create(command.Threshold);

        var rule = AlertRule.Create(
            command.Name,
            command.MetricType,
            command.Operator,
            threshold,
            severity,
            sourceFilter);

        await _ruleRepository.AddAsync(rule, cancellationToken);

        await DomainEventCommit.SaveAndDispatchAsync(
            _unitOfWork,
            _eventDispatcher,
            [rule],
            cancellationToken);

        return AlertRuleDto.FromEntity(rule);
    }
}
