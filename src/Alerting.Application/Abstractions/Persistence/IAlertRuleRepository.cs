
using Alerting.Domain.Entities;

namespace Alerting.Application.Abstractions.Persistence;

public interface IAlertRuleRepository
{
    Task<AlertRule?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AlertRule>> GetActiveRulesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AlertRule>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        AlertRule alertRule,
        CancellationToken cancellationToken = default);

    void Update(AlertRule alertRule);
}
