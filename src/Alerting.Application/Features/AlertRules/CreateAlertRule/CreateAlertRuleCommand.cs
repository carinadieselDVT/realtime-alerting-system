
using Alerting.Domain.Enums;

namespace Alerting.Application.Features.AlertRules.CreateAlertRule;

public record CreateAlertRuleCommand(
    string Name,
    MetricType MetricType,
    ComparisonOperator Operator,
    double Threshold,
    string Severity,
    string? SourceFilter);
