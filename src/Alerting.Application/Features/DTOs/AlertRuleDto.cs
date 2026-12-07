
using Alerting.Domain.Entities;

namespace Alerting.Application.DTOs;

public record AlertRuleDto(
    Guid Id,
    string Name,
    string MetricType,
    string ComparisonOperator,
    double Threshold,
    string Severity,
    string? SourceFilter,
    bool IsActive)
{
    public static AlertRuleDto FromEntity(AlertRule rule) =>
        new(
            rule.Id,
            rule.Name,
            rule.MetricType.ToString(),
            rule.Operator.ToString(),
            rule.Threshold.Value,
            rule.Severity.ToString(),
            rule.SourceFilter?.Value,
            rule.IsActive);
}
