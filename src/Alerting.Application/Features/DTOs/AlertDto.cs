
using Alerting.Domain.Entities;

namespace Alerting.Application.DTOs;

public record AlertDto(
    Guid Id,
    Guid AlertRuleId,
    string SourceId,
    string MetricType,
    double TriggeredValue,
    double Threshold,
    string Severity,
    string Status,
    DateTime TriggeredAt,
    string? AcknowledgedBy,
    DateTime? AcknowledgedAt,
    DateTime? ResolvedAt)
{
    public static AlertDto FromEntity(Alert alert) =>
        new(
            alert.Id,
            alert.AlertRuleId,
            alert.SourceId.Value,
            alert.MetricType.ToString(),
            alert.TriggeredValue.Value,
            alert.Threshold.Value,
            alert.Severity.ToString(),
            alert.Status.ToString(),
            alert.TriggeredAt,
            alert.AcknowledgedBy,
            alert.AcknowledgedAt,
            alert.ResolvedAt);
}
