
using Alerting.Application.Abstractions.Persistence;
using Alerting.Application.DTOs;

namespace Alerting.Application.Features.AlertRules.GetAlertRules;

public class GetAlertRulesHandler
{
    private readonly IAlertRuleRepository _ruleRepository;

    public GetAlertRulesHandler(IAlertRuleRepository ruleRepository)
    {
        _ruleRepository = ruleRepository;
    }

    public async Task<IReadOnlyList<AlertRuleDto>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var rules = await _ruleRepository.GetAllAsync(cancellationToken);

        return rules
            .Select(AlertRuleDto.FromEntity)
            .ToList();
    }
}
