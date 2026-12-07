
using Alerting.Application.Abstractions.Persistence;
using Alerting.Application.DTOs;

namespace Alerting.Application.Features.Alerts.GetAlerts;

public class GetAlertsHandler
{
    private readonly IAlertRepository _alertRepository;

    public GetAlertsHandler(IAlertRepository alertRepository)
    {
        _alertRepository = alertRepository;
    }

    public async Task<PagedResult<AlertDto>> HandleAsync(
        GetAlertsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.Page < 1)
            throw new ArgumentOutOfRangeException(
                nameof(query.Page),
                "Page must be at least 1.");

        if (query.PageSize < 1 || query.PageSize > 100)
            throw new ArgumentOutOfRangeException(
                nameof(query.PageSize),
                "Page size must be between 1 and 100.");

        string[] allowedSortFields =
        [
            "TriggeredAt",
            "Severity",
            "Status",
            "SourceId",
            "MetricType",
            "AlertRuleId"
        ];

        if (string.IsNullOrWhiteSpace(query.SortBy) ||
            !allowedSortFields.Contains(
                query.SortBy,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Sort field is not supported.",
                nameof(query.SortBy));
        }

        return await _alertRepository.GetAlertsAsync(
            query,
            cancellationToken);
    }
}
