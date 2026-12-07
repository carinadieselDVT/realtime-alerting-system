using Alerting.Application.Abstractions.Notifications;
using Alerting.Application.Abstractions.Persistence;
using Alerting.Domain.Common;

namespace Alerting.Application.Features;

internal static class DomainEventCommit
{
    public static async Task SaveAndDispatchAsync(
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher,
        IEnumerable<Entity> entities,
        CancellationToken cancellationToken)
    {
        var entitiesToClear = entities.ToArray();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var domainEvents = entitiesToClear
            .SelectMany(entity => entity.DomainEvents)
            .ToArray();

        if (domainEvents.Length > 0)
        {
            await eventDispatcher.DispatchAsync(
                domainEvents,
                cancellationToken);
        }

        foreach (var entity in entitiesToClear)
        {
            entity.ClearDomainEvents();
        }
    }
}
