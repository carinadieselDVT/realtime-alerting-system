using Alerting.Application.Abstractions.Persistence;
using Alerting.Application.DTOs;
using Alerting.Application.Features.Alerts.GetAlerts;
using Alerting.Domain.Entities;
using Alerting.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Alerting.Infrastructure.Persistence.Repositories;

public sealed class AlertRepository : IAlertRepository
{
    private readonly AlertingDbContext _context;

    public AlertRepository(AlertingDbContext context)
    {
        _context = context;
    }

    public Task<Alert?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.Alerts
            .SingleOrDefaultAsync(
                alert => alert.Id == id,
                cancellationToken);
    }

    public Task<bool> ExistsOpenAlertAsync(
        Guid alertRuleId,
        SourceId sourceId,
        CancellationToken cancellationToken = default)
    {
        var source = sourceId.Value;

        return _context.Alerts
            .AsNoTracking()
            .AnyAsync(
                alert => alert.AlertRuleId == alertRuleId &&
                         EF.Property<string>(alert, "SourceId") == source &&
                         alert.Status == Domain.Enums.AlertStatus.Open,
                cancellationToken);
    }

    public async Task AddAsync(
        Alert alert,
        CancellationToken cancellationToken = default)
    {
        await _context.Alerts.AddAsync(alert, cancellationToken);
    }

    public void Update(Alert alert)
    {
        _context.Alerts.Update(alert);
    }

    public async Task<PagedResult<AlertDto>> GetAlertsAsync(
        GetAlertsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Alert> alerts = _context.Alerts.AsNoTracking();

        if (query.Status.HasValue)
        {
            alerts = alerts.Where(alert => alert.Status == query.Status.Value);
        }

        if (query.Severity.HasValue)
        {
            alerts = alerts.Where(alert =>
                alert.Severity == query.Severity.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.SourceId))
        {
            var sourceId = query.SourceId.Trim();
            alerts = alerts.Where(alert =>
                EF.Property<string>(alert, "SourceId") == sourceId);
        }

        alerts = ApplySorting(alerts, query.SortBy, query.SortDescending);

        var totalCount = await alerts.CountAsync(cancellationToken);

        var entities = await alerts
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var items = entities
            .Select(AlertDto.FromEntity)
            .ToList();

        return new PagedResult<AlertDto>(
            items,
            query.Page,
            query.PageSize,
            totalCount);
    }

    private static IQueryable<Alert> ApplySorting(
        IQueryable<Alert> alerts,
        string? sortBy,
        bool sortDescending)
    {
        sortBy = string.IsNullOrWhiteSpace(sortBy)
            ? "TriggeredAt"
            : sortBy;

        IOrderedQueryable<Alert> ordered = sortBy.ToLowerInvariant() switch
        {
            "severity" => sortDescending
                ? alerts.OrderByDescending(alert => alert.Severity)
                : alerts.OrderBy(alert => alert.Severity),
            "status" => sortDescending
                ? alerts.OrderByDescending(alert => alert.Status)
                : alerts.OrderBy(alert => alert.Status),
            "sourceid" => sortDescending
                ? alerts.OrderByDescending(alert =>
                    EF.Property<string>(alert, "SourceId"))
                : alerts.OrderBy(alert =>
                    EF.Property<string>(alert, "SourceId")),
            "metrictype" => sortDescending
                ? alerts.OrderByDescending(alert => alert.MetricType)
                : alerts.OrderBy(alert => alert.MetricType),
            "alertruleid" => sortDescending
                ? alerts.OrderByDescending(alert => alert.AlertRuleId)
                : alerts.OrderBy(alert => alert.AlertRuleId),
            _ => sortDescending
                ? alerts.OrderByDescending(alert => alert.TriggeredAt)
                : alerts.OrderBy(alert => alert.TriggeredAt)
        };

        return ordered.ThenByDescending(alert => alert.Id);
    }
}
