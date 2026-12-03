
using Alerting.Domain.Entities;
using Alerting.Domain.Enums;
using Alerting.Domain.ValueObjects;

public class AlertTests
{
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
    }

    // Acknowledgement tests

    [Fact]
    public void Acknowledge_RecordsAcknowledgingUserAndTime()
    {
        var alert = CreateAlert();
        var beforeAcknowledgement = DateTime.UtcNow;

        alert.Acknowledge("on-call");

        Assert.Equal(AlertStatus.Acknowledged, alert.Status);
        Assert.Equal("on-call", alert.AcknowledgedBy);

        Assert.InRange(
            alert.AcknowledgedAt!.Value,
            beforeAcknowledgement,
            DateTime.UtcNow);

        Assert.Null(alert.ResolvedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Acknowledge_ThrowsWhenUserIsBlank(string acknowledgedBy)
    {
        var alert = CreateAlert();

        Assert.Throws<ArgumentException>(
            () => alert.Acknowledge(acknowledgedBy));

        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Null(alert.AcknowledgedBy);
        Assert.Null(alert.AcknowledgedAt);
    }

    [Fact]
    public void Acknowledge_ThrowsWhenUserIsNull()
    {
        var alert = CreateAlert();

        Assert.Throws<ArgumentException>(
            () => alert.Acknowledge(null!));

        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Null(alert.AcknowledgedBy);
    }

    [Fact]
    public void Acknowledge_ThrowsWhenAlertIsNotOpen()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call");

        Assert.Throws<InvalidOperationException>(
            () => alert.Acknowledge("another-user"));

        Assert.Equal(AlertStatus.Acknowledged, alert.Status);
        Assert.Equal("on-call", alert.AcknowledgedBy);
    }

    [Fact]
    public void Acknowledge_ThrowsWhenAlertIsResolved()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call");
        alert.Resolve();

        Assert.Throws<InvalidOperationException>(
            () => alert.Acknowledge("another-user"));

        Assert.Equal(AlertStatus.Resolved, alert.Status);
        Assert.Equal("on-call", alert.AcknowledgedBy);
    }

    // Resolution tests

    [Fact]
    public void Resolve_RecordsTimeWhenAlertIsAcknowledged()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call");

        var beforeResolution = DateTime.UtcNow;

        alert.Resolve();

        Assert.Equal(AlertStatus.Resolved, alert.Status);

        Assert.InRange(
            alert.ResolvedAt!.Value,
            beforeResolution,
            DateTime.UtcNow);
    }

    [Fact]
    public void Resolve_ThrowsWhenAlertIsNotAcknowledged()
    {
        var alert = CreateAlert();

        Assert.Throws<InvalidOperationException>(
            () => alert.Resolve());

        Assert.Equal(AlertStatus.Open, alert.Status);
        Assert.Null(alert.ResolvedAt);
    }

    [Fact]
    public void Resolve_ThrowsWhenAlertIsAlreadyResolved()
    {
        var alert = CreateAlert();
        alert.Acknowledge("on-call");
        alert.Resolve();

        Assert.Throws<InvalidOperationException>(
            () => alert.Resolve());

        Assert.Equal(AlertStatus.Resolved, alert.Status);
    }
}
