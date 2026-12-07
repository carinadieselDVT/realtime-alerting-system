
using Alerting.Domain.Enums;

namespace Alerting.Application.Features.AlertRules.UpdateAlertRule;

public record UpdateAlertRuleCommand(
    Guid RuleId,
    string Name,
    MetricType MetricType,
    ComparisonOperator Operator,
    double Threshold,
    string Severity,
    string? SourceFilter);
