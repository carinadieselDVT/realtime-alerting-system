
using Alerting.Domain.Entities;
using Alerting.Domain.Enums;
using Alerting.Domain.Events;
using Alerting.Domain.ValueObjects;

public class AlertTests
{
    private static readonly DateTime AcknowledgedAt =
        new(2026, 12, 3, 7, 1, 0, DateTimeKind.Utc);

    private static readonly DateTime ResolvedAt =
        new(2026, 12, 3, 7, 2, 0, DateTimeKind.Utc);

    private static Alert CreateAlert() =>
        Alert.Create(
            Guid.NewGuid(),
            SourceId.Create("server-1"),
            MetricType.Cpu,
            MetricValue.Create(90),
            Threshold.Create(80),
            Severity.High,
            new DateTime(2026, 12, 3, 7, 0, 0, DateTimeKind.Utc));

    // Creation tests

    [Fact]
    public void Create_InitializesAlertAsOpen()
    {
        var alertRuleId = Guid.NewGuid();
        var triggeredAt = new DateTime(
            2026, 12, 3, 7, 0, 0, DateTimeKind.Utc);

        var alert = Alert.Create(
            alertRuleId,
            SourceId.Create("server-1"),
            MetricType.Cpu,
            MetricValue.Create(90),
            Threshold.Create(80),
            Severity.High,
            triggeredAt);

        Assert.NotEqual(Guid.Empty, alert.Id);
        Assert.Equal(alertRuleId, alert.AlertRuleId);
        Assert.Equal(SourceId.Create("server-1"), alert.SourceId);
        Assert.Equal(MetricType.Cpu, alert.MetricType);
        Assert.Equal(90, alert.TriggeredValue.Value);
        Assert.Equal(80, alert.Threshold.Value);
        Assert.Equal(Severity.High, alert.Severity);
        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Equal(triggeredAt, alert.TriggeredAt);
        Assert.Null(alert.AcknowledgedBy);
        Assert.Null(alert.AcknowledgedAt);
        Assert.Null(alert.ResolvedAt);

        var raisedEvent = Assert.IsType<AlertRaised>(
            Assert.Single(alert.DomainEvents));
        Assert.Equal(alert.Id, raisedEvent.AlertId);
        Assert.Equal(alert.AlertRuleId, raisedEvent.AlertRuleId);
        Assert.Equal(alert.TriggeredAt, raisedEvent.TriggeredAt);
        Assert.Equal(
            raisedEvent.TriggeredAt,
            ((IDomainEvent)raisedEvent).OccurredAt);
    }

    // Acknowledgement tests

    [Fact]
    public void Acknowledge_RecordsAcknowledgingUserAndTime()
    {
        var alert = CreateAlert();

        alert.Acknowledge("on-call", AcknowledgedAt);

        Assert.Equal(AlertStatus.Acknowledged, alert.Status);
        Assert.Equal("on-call", alert.AcknowledgedBy);
        Assert.Equal(AcknowledgedAt, alert.AcknowledgedAt);

        Assert.Null(alert.ResolvedAt);

        var acknowledgedEvent = Assert.IsType<AlertStatusChanged>(
            alert.DomainEvents.Last());
        Assert.Equal(alert.Id, acknowledgedEvent.AlertId);
        Assert.Equal(AlertStatus.Open, acknowledgedEvent.PreviousStatus);
        Assert.Equal(AlertStatus.Acknowledged, acknowledgedEvent.NewStatus);
        Assert.Equal("on-call", acknowledgedEvent.ChangedBy);
        Assert.Equal(alert.AcknowledgedAt, acknowledgedEvent.ChangedAt);
        Assert.Equal(
            acknowledgedEvent.ChangedAt,
            ((IDomainEvent)acknowledgedEvent).OccurredAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Acknowledge_ThrowsWhenUserIsBlank(string acknowledgedBy)
    {
        var alert = CreateAlert();

        Assert.Throws<ArgumentException>(
            () => alert.Acknowledge(acknowledgedBy, AcknowledgedAt));

        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Null(alert.AcknowledgedBy);
        Assert.Null(alert.AcknowledgedAt);
    }

    [Fact]
    public void Acknowledge_ThrowsWhenUserIsNull()
    {
        var alert = CreateAlert();

        Assert.Throws<ArgumentException>(
            () => alert.Acknowledge(null!, AcknowledgedAt));

        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Null(alert.AcknowledgedBy);
    }

    [Fact]
    public void Acknowledge_ThrowsWhenAlertIsNotOpen()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call", AcknowledgedAt);

        Assert.Throws<InvalidOperationException>(
            () => alert.Acknowledge("another-user", AcknowledgedAt));

        Assert.Equal(AlertStatus.Acknowledged, alert.Status);
        Assert.Equal("on-call", alert.AcknowledgedBy);
    }

    [Fact]
    public void Acknowledge_ThrowsWhenAlertIsResolved()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call", AcknowledgedAt);
        alert.Resolve(ResolvedAt);

        Assert.Throws<InvalidOperationException>(
            () => alert.Acknowledge("another-user", AcknowledgedAt));

        Assert.Equal(AlertStatus.Resolved, alert.Status);
        Assert.Equal("on-call", alert.AcknowledgedBy);
    }

    // Resolution tests

    [Fact]
    public void Resolve_RecordsTimeWhenAlertIsAcknowledged()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call", AcknowledgedAt);
        alert.Resolve(ResolvedAt);

        Assert.Equal(AlertStatus.Resolved, alert.Status);
        Assert.Equal(ResolvedAt, alert.ResolvedAt);

        var resolvedEvent = Assert.IsType<AlertStatusChanged>(
            alert.DomainEvents.Last());
        Assert.Equal(alert.Id, resolvedEvent.AlertId);
        Assert.Equal(AlertStatus.Acknowledged, resolvedEvent.PreviousStatus);
        Assert.Equal(AlertStatus.Resolved, resolvedEvent.NewStatus);
        Assert.Null(resolvedEvent.ChangedBy);
        Assert.Equal(alert.ResolvedAt, resolvedEvent.ChangedAt);
        Assert.Equal(
            resolvedEvent.ChangedAt,
            ((IDomainEvent)resolvedEvent).OccurredAt);
    }

    [Fact]
    public void Resolve_ThrowsWhenAlertIsNotAcknowledged()
    {
        var alert = CreateAlert();

        Assert.Throws<InvalidOperationException>(
            () => alert.Resolve(ResolvedAt));

        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Null(alert.ResolvedAt);
    }

    [Fact]
    public void Resolve_ThrowsWhenAlertIsAlreadyResolved()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call", AcknowledgedAt);
        alert.Resolve(ResolvedAt);

        Assert.Throws<InvalidOperationException>(
            () => alert.Resolve(ResolvedAt));

        Assert.Equal(AlertStatus.Resolved, alert.Status);
    }
}
