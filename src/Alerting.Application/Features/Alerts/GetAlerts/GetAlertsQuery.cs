
using Alerting.Domain.Enums;

namespace Alerting.Application.Features.Alerts.GetAlerts;

public record GetAlertsQuery(
    AlertStatus? Status = null,
    Severity? Severity = null,
    string? SourceId = null,
    string? SortBy = "TriggeredAt",
    bool SortDescending = true,
    int Page = 1,
    int PageSize = 20);
