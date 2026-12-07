using Alerting.Application.Abstractions;
using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.Abstractions.Persistence;
using Alerting.Application.DTOs;
using Alerting.Application.Features.Alerts.GetAlerts;
using Alerting.Domain.Entities;
using Alerting.Domain.Events;

internal class FakeAlertRepository : IAlertRepository
{
    private readonly Dictionary<Guid, Alert> _alerts = [];

    public FakeAlertRepository(params Alert[] alerts)
    {
        foreach (var alert in alerts)
        {
            _alerts.Add(alert.Id, alert);
        }
    }

    public bool DuplicateExists { get; set; }

    public int AddCount { get; private set; }

    public int UpdateCount { get; private set; }

    public PagedResult<AlertDto> QueryResult { get; set; } =
        new([], 1, 20, 0);

    public GetAlertsQuery? LastQuery { get; private set; }

    public IReadOnlyCollection<Alert> Alerts => _alerts.Values;

    public Task<Alert?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _alerts.TryGetValue(id, out var alert);
        return Task.FromResult(alert);
    }

    public Task<bool> ExistsOpenAlertAsync(
        Guid alertRuleId,
        Alerting.Domain.ValueObjects.SourceId sourceId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(DuplicateExists);

    public Task AddAsync(
        Alert alert,
        CancellationToken cancellationToken = default)
    {
        _alerts.Add(alert.Id, alert);
        AddCount++;
        return Task.CompletedTask;
    }

    public void Update(Alert alert)
    {
        _alerts[alert.Id] = alert;
        UpdateCount++;
    }

    public Task<PagedResult<AlertDto>> GetAlertsAsync(
        GetAlertsQuery query,
        CancellationToken cancellationToken = default)
    {
        LastQuery = query;
        return Task.FromResult(QueryResult);
    }
}

internal class FakeAlertRuleRepository : IAlertRuleRepository
{
    private readonly List<AlertRule> _rules;

    public FakeAlertRuleRepository(params AlertRule[] rules)
    {
        _rules = rules.ToList();
    }

    public int AddCount { get; private set; }

    public int UpdateCount { get; private set; }

    public Task<AlertRule?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_rules.SingleOrDefault(rule => rule.Id == id));

    public Task<IReadOnlyList<AlertRule>> GetActiveRulesAsync(
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<AlertRule>>(
            _rules.Where(rule => rule.IsActive).ToArray());

    public Task<IReadOnlyList<AlertRule>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<AlertRule>>(_rules.ToArray());

    public Task AddAsync(
        AlertRule alertRule,
        CancellationToken cancellationToken = default)
    {
        _rules.Add(alertRule);
        AddCount++;
        return Task.CompletedTask;
    }

    public void Update(AlertRule alertRule)
    {
        UpdateCount++;
    }
}

internal class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(1);
    }
}

internal class FakeDomainEventDispatcher : IDomainEventDispatcher
{
    public List<IDomainEvent> DispatchedEvents { get; } = [];

    public Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default)
    {
        DispatchedEvents.AddRange(domainEvents);
        return Task.CompletedTask;
    }
}

internal class FakeClock(DateTime utcNow) : IClock
{
    public DateTime UtcNow { get; } = utcNow;
}
