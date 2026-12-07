using Alerting.Application;
using Alerting.Application.DTOs;
using Alerting.Application.Features.AlertRules.CreateAlertRule;
using Alerting.Application.Features.AlertRules.DeactivateAlertRule;
using Alerting.Application.Features.AlertRules.GetAlertRules;
using Alerting.Application.Features.AlertRules.UpdateAlertRule;
using Alerting.Application.Features.Alerts.AcknowledgeAlert;
using Alerting.Application.Features.Alerts.GetAlerts;
using Alerting.Application.Features.Alerts.ResolveAlert;
using Alerting.Application.Features.Readings.ProcessMetricReading;
using Alerting.Domain.Entities;
using Alerting.Domain.Enums;
using Alerting.Domain.Events;
using Alerting.Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

public class ApplicationHandlerTests
{
    private static readonly DateTime Now =
        new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task ProcessMetricReading_CreatesAlertAndDispatchesRaisedEvent()
    {
        var alertRepository = new FakeAlertRepository();
        var ruleRepository = new FakeAlertRuleRepository(CreateRule());
        var unitOfWork = new FakeUnitOfWork();
        var dispatcher = new FakeDomainEventDispatcher();
        var handler = new ProcessMetricReadingHandler(
            ruleRepository,
            alertRepository,
            unitOfWork,
            dispatcher);
        var reading = MetricReading.Create(
            SourceId.Create("server-1"),
            MetricType.Cpu,
            MetricValue.Create(90),
            Now);

        await handler.HandleAsync(new ProcessMetricReadingCommand(reading));

        var alert = Assert.Single(alertRepository.Alerts);
        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Equal(1, unitOfWork.SaveCount);
        Assert.IsType<AlertRaised>(Assert.Single(dispatcher.DispatchedEvents));
        Assert.Empty(alert.DomainEvents);
    }

    [Fact]
    public async Task AcknowledgeAlert_SavesAndDispatchesStatusEvent()
    {
        var alert = CreateAlert();
        alert.ClearDomainEvents();
        var alertRepository = new FakeAlertRepository(alert);
        var unitOfWork = new FakeUnitOfWork();
        var dispatcher = new FakeDomainEventDispatcher();
        var handler = new AcknowledgeAlertHandler(
            alertRepository,
            unitOfWork,
            new FakeClock(Now),
            dispatcher);

        await handler.HandleAsync(
            new AcknowledgeAlertCommand(alert.Id, "on-call"));

        var statusEvent =
            Assert.IsType<AlertStatusChanged>(
                Assert.Single(dispatcher.DispatchedEvents));
        Assert.Equal(AlertStatus.Open, statusEvent.PreviousStatus);
        Assert.Equal(AlertStatus.Acknowledged, statusEvent.NewStatus);
        Assert.Equal(Now, alert.AcknowledgedAt);
        Assert.Equal(1, alertRepository.UpdateCount);
        Assert.Equal(1, unitOfWork.SaveCount);
        Assert.Empty(alert.DomainEvents);
    }

    [Fact]
    public async Task ResolveAlert_SavesAndDispatchesStatusEvent()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call", Now.AddMinutes(-1));
        alert.ClearDomainEvents();
        var alertRepository = new FakeAlertRepository(alert);
        var unitOfWork = new FakeUnitOfWork();
        var dispatcher = new FakeDomainEventDispatcher();
        var handler = new ResolveAlertHandler(
            alertRepository,
            unitOfWork,
            new FakeClock(Now),
            dispatcher);

        await handler.HandleAsync(new ResolveAlertCommand(alert.Id));

        var statusEvent =
            Assert.IsType<AlertStatusChanged>(
                Assert.Single(dispatcher.DispatchedEvents));
        Assert.Equal(AlertStatus.Acknowledged, statusEvent.PreviousStatus);
        Assert.Equal(AlertStatus.Resolved, statusEvent.NewStatus);
        Assert.Equal(Now, alert.ResolvedAt);
        Assert.Equal(1, alertRepository.UpdateCount);
        Assert.Equal(1, unitOfWork.SaveCount);
        Assert.Empty(alert.DomainEvents);
    }

    [Fact]
    public async Task GetAlerts_ReturnsRepositoryPage()
    {
        var query = new GetAlertsQuery();
        var expected = new PagedResult<AlertDto>([], 1, 20, 0);
        var repository = new FakeAlertRepository
        {
            QueryResult = expected
        };
        var handler = new GetAlertsHandler(repository);

        var result = await handler.HandleAsync(query);

        Assert.Same(expected, result);
        Assert.Same(query, repository.LastQuery);
    }

    [Fact]
    public async Task GetAlerts_RejectsInvalidPage()
    {
        var handler = new GetAlertsHandler(new FakeAlertRepository());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => handler.HandleAsync(new GetAlertsQuery(Page: 0)));
    }

    [Fact]
    public async Task CreateAlertRule_SavesAndDispatchesCreatedEvent()
    {
        var repository = new FakeAlertRuleRepository();
        var unitOfWork = new FakeUnitOfWork();
        var dispatcher = new FakeDomainEventDispatcher();
        var handler = new CreateAlertRuleHandler(
            repository,
            unitOfWork,
            dispatcher);

        var result = await handler.HandleAsync(
            new CreateAlertRuleCommand(
                "CPU alert",
                MetricType.Cpu,
                ComparisonOperator.GreaterThan,
                80,
                "high",
                null));

        Assert.Equal("CPU alert", result.Name);
        Assert.Equal(1, repository.AddCount);
        Assert.Equal(1, unitOfWork.SaveCount);
        Assert.IsType<AlertRuleCreated>(
            Assert.Single(dispatcher.DispatchedEvents));
    }

    [Fact]
    public async Task UpdateAlertRule_SavesAndDispatchesUpdatedEvent()
    {
        var rule = CreateRule();
        rule.ClearDomainEvents();
        var repository = new FakeAlertRuleRepository(rule);
        var unitOfWork = new FakeUnitOfWork();
        var dispatcher = new FakeDomainEventDispatcher();
        var handler = new UpdateAlertRuleHandler(
            repository,
            unitOfWork,
            dispatcher);

        var result = await handler.HandleAsync(
            new UpdateAlertRuleCommand(
                rule.Id,
                "Memory alert",
                MetricType.Memory,
                ComparisonOperator.LessThan,
                70,
                "critical",
                "server-2"));

        Assert.Equal("Memory alert", result.Name);
        Assert.Equal(1, repository.UpdateCount);
        Assert.Equal(1, unitOfWork.SaveCount);
        Assert.IsType<AlertRuleUpdated>(
            Assert.Single(dispatcher.DispatchedEvents));
    }

    [Fact]
    public async Task DeactivateAlertRule_SavesAndDispatchesStatusEvent()
    {
        var rule = CreateRule();
        rule.ClearDomainEvents();
        var repository = new FakeAlertRuleRepository(rule);
        var unitOfWork = new FakeUnitOfWork();
        var dispatcher = new FakeDomainEventDispatcher();
        var handler = new DeactivateAlertRuleHandler(
            repository,
            unitOfWork,
            dispatcher);

        await handler.HandleAsync(new DeactivateAlertRuleCommand(rule.Id));

        Assert.False(rule.IsActive);
        Assert.Equal(1, repository.UpdateCount);
        Assert.Equal(1, unitOfWork.SaveCount);
        var statusEvent = Assert.IsType<AlertRuleStatusChanged>(
            Assert.Single(dispatcher.DispatchedEvents));
        Assert.False(statusEvent.IsActive);
    }

    [Fact]
    public async Task GetAlertRules_ReturnsMappedRules()
    {
        var rule = CreateRule();
        var handler = new GetAlertRulesHandler(
            new FakeAlertRuleRepository(rule));

        var results = await handler.HandleAsync();

        var result = Assert.Single(results);
        Assert.Equal(rule.Id, result.Id);
        Assert.Equal(rule.Name, result.Name);
    }

    [Fact]
    public void AddApplication_RegistersEveryHandler()
    {
        var services = new ServiceCollection();
        services.AddApplication();

        var registeredTypes = services
            .Select(descriptor => descriptor.ServiceType)
            .ToArray();

        Assert.Contains(typeof(ProcessMetricReadingHandler), registeredTypes);
        Assert.Contains(typeof(AcknowledgeAlertHandler), registeredTypes);
        Assert.Contains(typeof(ResolveAlertHandler), registeredTypes);
        Assert.Contains(typeof(GetAlertsHandler), registeredTypes);
        Assert.Contains(typeof(CreateAlertRuleHandler), registeredTypes);
        Assert.Contains(typeof(UpdateAlertRuleHandler), registeredTypes);
        Assert.Contains(typeof(DeactivateAlertRuleHandler), registeredTypes);
        Assert.Contains(typeof(GetAlertRulesHandler), registeredTypes);
    }

    private static AlertRule CreateRule() =>
        AlertRule.Create(
            "CPU alert",
            MetricType.Cpu,
            ComparisonOperator.GreaterThan,
            Threshold.Create(80),
            Severity.High);

    private static Alert CreateAlert() =>
        Alert.Create(
            Guid.NewGuid(),
            SourceId.Create("server-1"),
            MetricType.Cpu,
            MetricValue.Create(90),
            Threshold.Create(80),
            Severity.High,
            Now.AddMinutes(-5));
}
