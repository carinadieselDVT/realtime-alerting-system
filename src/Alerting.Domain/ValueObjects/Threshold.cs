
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
        if (value < 0)
            throw new ArgumentException(
                "Threshold cannot be negative.");

        return new Threshold(value);
    }
}
