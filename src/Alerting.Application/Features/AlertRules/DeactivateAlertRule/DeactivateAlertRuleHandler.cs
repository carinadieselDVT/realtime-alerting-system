using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.Abstractions.Persistence;

namespace Alerting.Application.Features.AlertRules.DeactivateAlertRule;

public class DeactivateAlertRuleHandler
{
    private readonly IAlertRuleRepository _ruleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _eventDispatcher;

    public DeactivateAlertRuleHandler(
        IAlertRuleRepository ruleRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher)
    {
        _ruleRepository = ruleRepository;
        _unitOfWork = unitOfWork;
        _eventDispatcher = eventDispatcher;
    }

    public async Task HandleAsync(
        DeactivateAlertRuleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.RuleId == Guid.Empty)
            throw new ArgumentException("Rule ID is required.", nameof(command));

        var rule = await _ruleRepository.GetByIdAsync(
            command.RuleId,
            cancellationToken);

        if (rule is null)
        {
            throw new KeyNotFoundException(
                $"Alert rule {command.RuleId} was not found.");
        }

        if (!rule.IsActive)
            return;

        rule.Deactivate();
        _ruleRepository.Update(rule);

        await DomainEventCommit.SaveAndDispatchAsync(
            _unitOfWork,
            _eventDispatcher,
            [rule],
            cancellationToken);
    }
}
