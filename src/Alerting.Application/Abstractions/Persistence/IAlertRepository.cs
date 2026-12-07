
using Alerting.Application.DTOs;
using Alerting.Application.Features.Alerts.GetAlerts;
using Alerting.Domain.Entities;
using Alerting.Domain.ValueObjects;

namespace Alerting.Application.Abstractions.Persistence;

public interface IAlertRepository
{
    Task<Alert?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsOpenAlertAsync(
        Guid alertRuleId,
        SourceId sourceId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Alert alert,
        CancellationToken cancellationToken = default);

    void Update(Alert alert);

    Task<PagedResult<AlertDto>> GetAlertsAsync(
        GetAlertsQuery query,
        CancellationToken cancellationToken = default);
}
