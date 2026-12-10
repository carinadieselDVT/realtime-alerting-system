using Alerting.Domain.Events;
using Alerting.Infrastructure.Notifications;

namespace Alerting.Api.IntegrationTests;

public class DomainEventDispatcherTests
{
    [Fact]
    public async Task DispatchAsync_invokes_handlers_for_matching_event_types()
    {
        var handler = new TestEventHandler();
        var dispatcher = new DomainEventDispatcher([handler]);
        var domainEvent = new TestEvent(DateTime.UtcNow);

        await dispatcher.DispatchAsync(
            [domainEvent, new UnhandledTestEvent(DateTime.UtcNow)]);

        Assert.Same(domainEvent, handler.HandledEvent);
    }

    private sealed record TestEvent(DateTime OccurredAt) : IDomainEvent;

    private sealed record UnhandledTestEvent(DateTime OccurredAt) : IDomainEvent;

    private sealed class TestEventHandler : DomainEventHandler<TestEvent>
    {
        public TestEvent? HandledEvent { get; private set; }

        protected override Task HandleAsync(
            TestEvent domainEvent,
            CancellationToken cancellationToken)
        {
            HandledEvent = domainEvent;
            return Task.CompletedTask;
        }
    }
}
