
using Alerting.Domain.Entities;
using Alerting.Domain.Enums;
using Alerting.Domain.Events;
using Alerting.Domain.ValueObjects;

public class AlertRuleTests
{
    private static AlertRule CreateRule(
        ComparisonOperator comparisonOperator = ComparisonOperator.GreaterThan,
        SourceId? sourceFilter = null) =>
        AlertRule.Create(
            "CPU alert",
            MetricType.Cpu,
            comparisonOperator,
            Threshold.Create(80),
            Severity.High,
            sourceFilter);

    private static MetricReading CreateReading(
        double value,
        MetricType metricType = MetricType.Cpu,
        SourceId? sourceId = null) =>
        MetricReading.Create(
            sourceId ?? SourceId.Create("server-1"),
            metricType,
            MetricValue.Create(value),
            DateTime.UtcNow);

    // Creation tests
    [Fact]
    public void Create_InitializesRuleAsActive()
    {
        var rule = CreateRule();

        Assert.NotEqual(Guid.Empty, rule.Id);
        Assert.Equal("CPU alert", rule.Name);
        Assert.Equal(MetricType.Cpu, rule.MetricType);
        Assert.Equal(ComparisonOperator.GreaterThan, rule.Operator);
        Assert.Equal(80, rule.Threshold.Value);
        Assert.Equal(Severity.High, rule.Severity);
        Assert.True(rule.IsActive);

        var createdEvent = Assert.IsType<AlertRuleCreated>(
            Assert.Single(rule.DomainEvents));
        Assert.Equal(rule.Id, createdEvent.AlertRuleId);
        Assert.Equal(rule.Name, createdEvent.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_ThrowsWhenNameIsBlank(string name)
    {
        Assert.Throws<ArgumentException>(() =>
            AlertRule.Create(
                name,
                MetricType.Cpu,
                ComparisonOperator.GreaterThan,
                Threshold.Create(80),
                Severity.High));
    }

    [Fact]
    public void Create_ThrowsWhenNameIsNull()
    {
        Assert.Throws<ArgumentException>(() =>
            AlertRule.Create(
                null!,
                MetricType.Cpu,
                ComparisonOperator.GreaterThan,
                Threshold.Create(80),
                Severity.High));
    }

    [Fact]
    public void Create_ThrowsWhenComparisonOperatorIsInvalid()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AlertRule.Create(
                "CPU alert",
                MetricType.Cpu,
                (ComparisonOperator)999,
                Threshold.Create(80),
                Severity.High));
    }

    [Fact]
    public void Create_ThrowsWhenMetricTypeIsInvalid()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AlertRule.Create(
                "CPU alert",
                (MetricType)999,
                ComparisonOperator.GreaterThan,
                Threshold.Create(80),
                Severity.High));
    }

    [Fact]
    public void Create_ThrowsWhenSeverityIsInvalid()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AlertRule.Create(
                "CPU alert",
                MetricType.Cpu,
                ComparisonOperator.GreaterThan,
                Threshold.Create(80),
                (Severity)999));
    }

    [Fact]
    public void Create_ThrowsWhenThresholdIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            AlertRule.Create(
                "CPU alert",
                MetricType.Cpu,
                ComparisonOperator.GreaterThan,
                null!,
                Severity.High));
    }

    [Fact]
    public void UpdateDetails_RaisesUpdatedEvent()
    {
        var rule = CreateRule();
        rule.ClearDomainEvents();

        rule.UpdateDetails(
            "Memory alert",
            MetricType.Memory,
            ComparisonOperator.LessThan,
            Threshold.Create(70),
            Severity.Critical,
            SourceId.Create("server-2"));

        var updatedEvent = Assert.IsType<AlertRuleUpdated>(
            Assert.Single(rule.DomainEvents));
        Assert.Equal(rule.Id, updatedEvent.AlertRuleId);
        Assert.Equal("CPU alert", updatedEvent.PreviousName);
        Assert.Equal("Memory alert", updatedEvent.NewName);
    }

    // Evaluation tests

    [Theory]
    [InlineData(ComparisonOperator.GreaterThan, 81, true)]
    [InlineData(ComparisonOperator.GreaterThan, 80, false)]
    [InlineData(ComparisonOperator.GreaterThan, 79, false)]
    [InlineData(ComparisonOperator.LessThan, 79, true)]
    [InlineData(ComparisonOperator.LessThan, 80, false)]
    [InlineData(ComparisonOperator.LessThan, 81, false)]
    public void Evaluate_AppliesStrictThresholdComparison(
        ComparisonOperator comparisonOperator,
        double value,
        bool expected)
    {
        var rule = CreateRule(comparisonOperator);

        Assert.Equal(expected, rule.Evaluate(CreateReading(value)));
    }

    [Fact]
    public void Evaluate_ReturnsFalseWhenMetricTypeDoesNotMatch()
    {
        var rule = CreateRule();

        Assert.False(rule.Evaluate(CreateReading(90, MetricType.Memory)));
    }

    // Source filter tests

    [Fact]
    public void Evaluate_ReturnsFalseWhenSourceFilterDoesNotMatch()
    {
        var rule = CreateRule(
            sourceFilter: SourceId.Create("server-1"));

        Assert.False(rule.Evaluate(
            CreateReading(
                90,
                sourceId: SourceId.Create("server-2"))));
    }

    [Fact]
    public void Evaluate_ReturnsTrueWhenSourceFilterMatches()
    {
        var rule = CreateRule(
            sourceFilter: SourceId.Create("server-1"));

        var reading = CreateReading(
            90,
            sourceId: SourceId.Create("server-1"));

        Assert.True(rule.Evaluate(reading));
    }

    [Fact]
    public void Evaluate_ReturnsTrueWhenNoSourceFilterIsConfigured()
    {
        var rule = CreateRule();

        var reading = CreateReading(
            90,
            sourceId: SourceId.Create("server-2"));

        Assert.True(rule.Evaluate(reading));
    }

    // Activation tests

    [Fact]
    public void Deactivate_SetsIsActiveToFalse()
    {
        var rule = CreateRule();
        rule.ClearDomainEvents();

        rule.Deactivate();

        Assert.False(rule.IsActive);
        var statusChangedEvent = Assert.IsType<AlertRuleStatusChanged>(
            Assert.Single(rule.DomainEvents));
        Assert.False(statusChangedEvent.IsActive);
    }

    [Fact]
    public void Activate_SetsIsActiveToTrue()
    {
        var rule = CreateRule();
        rule.Deactivate();
        rule.ClearDomainEvents();

        rule.Activate();

        Assert.True(rule.IsActive);
        var statusChangedEvent = Assert.IsType<AlertRuleStatusChanged>(
            Assert.Single(rule.DomainEvents));
        Assert.True(statusChangedEvent.IsActive);
    }

    [Fact]
    public void Evaluate_ReturnsFalseWhenRuleIsInactive()
    {
        var rule = CreateRule();
        var reading = CreateReading(90);

        rule.Deactivate();

        Assert.False(rule.Evaluate(reading));
    }
}
