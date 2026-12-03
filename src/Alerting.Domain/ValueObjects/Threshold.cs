
namespace Alerting.Domain.ValueObjects;

public record Threshold
{
    public double Value { get; }

    private Threshold(double value)
    {
        Value = value;
    }

    public static Threshold Create(double value)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(
                nameof(value),
                "Threshold must be finite.");

        if (value < 0)
            throw new ArgumentOutOfRangeException(
                nameof(value),
                "Threshold cannot be negative.");

        return new Threshold(value);
    }
}
