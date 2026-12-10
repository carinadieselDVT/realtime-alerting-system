using Alerting.Application.Abstractions.Persistence;

namespace Alerting.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AlertingDbContext _context;

    public UnitOfWork(AlertingDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
