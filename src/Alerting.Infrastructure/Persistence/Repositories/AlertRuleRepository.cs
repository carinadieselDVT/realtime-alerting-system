using Alerting.Application.Abstractions.Persistence;
using Alerting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alerting.Infrastructure.Persistence.Repositories;

public sealed class AlertRuleRepository : IAlertRuleRepository
{
    private readonly AlertingDbContext _context;

    public AlertRuleRepository(AlertingDbContext context)
    {
        _context = context;
    }

    public Task<AlertRule?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.AlertRules
            .SingleOrDefaultAsync(
                rule => rule.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<AlertRule>> GetActiveRulesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.AlertRules
            .AsNoTracking()
            .Where(rule => rule.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AlertRule>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.AlertRules
            .AsNoTracking()
            .OrderBy(rule => rule.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        AlertRule alertRule,
        CancellationToken cancellationToken = default)
    {
        await _context.AlertRules.AddAsync(alertRule, cancellationToken);
    }

    public void Update(AlertRule alertRule)
    {
        _context.AlertRules.Update(alertRule);
    }
}
