using Alerting.Domain.Enums;
using Alerting.Domain.ValueObjects;

public class ValueObjectTests
{
    [Fact]
    public void Threshold_CreateRejectsNegativeAndNonFiniteValues()
    {
        var invalidValues = new[]
        {
            -1d,
            double.NaN,
            double.PositiveInfinity,
            double.NegativeInfinity
        };

        foreach (var value in invalidValues)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Threshold.Create(value));
        }
    }

    [Fact]
    public void SourceId_CreateRejectsBlankValue()
    {
        Assert.Throws<ArgumentException>(() => SourceId.Create(" "));
    }

    [Fact]
    public void MetricValue_CreateRejectsNegativeAndNonFiniteValues()
    {
        var invalidValues = new[]
        {
            -1d,
            double.NaN,
            double.PositiveInfinity,
            double.NegativeInfinity
        };

        foreach (var value in invalidValues)
        {
            Assert.Throws<ArgumentException>(
                () => MetricValue.Create(value));
        }
    }

    [Fact]
    public void MetricReading_CreateRejectsNullSourceId()
    {
        Assert.Throws<ArgumentNullException>(() =>
            MetricReading.Create(
                null!,
                MetricType.Cpu,
                MetricValue.Create(10),
                DateTime.UtcNow));
    }

    [Fact]
    public void MetricReading_CreateRejectsInvalidMetricType()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            MetricReading.Create(
                SourceId.Create("server-1"),
                (MetricType)999,
                MetricValue.Create(10),
                DateTime.UtcNow));
    }

    [Fact]
    public void MetricReading_CreateRejectsNullMetricValue()
    {
        Assert.Throws<ArgumentNullException>(() =>
            MetricReading.Create(
                SourceId.Create("server-1"),
                MetricType.Cpu,
                null!,
                DateTime.UtcNow));
    }

    [Fact]
    public void MetricReading_CreateRejectsMissingTimestamp()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            MetricReading.Create(
                SourceId.Create("server-1"),
                MetricType.Cpu,
                MetricValue.Create(10),
                default));
    }
}
