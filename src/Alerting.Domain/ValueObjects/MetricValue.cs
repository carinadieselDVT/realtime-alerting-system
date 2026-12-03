
namespace Alerting.Domain.ValueObjects;

public record MetricValue
{
    public double Value { get; }

    private MetricValue(double value)
    {
        Value = value;
    }

    public static MetricValue Create(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentException(
                "Metric value must be a valid number.");
        }

        if (value < 0)
        {
            throw new ArgumentException(
                "Metric value cannot be negative.");
        }

        return new MetricValue(value);
    }
}
