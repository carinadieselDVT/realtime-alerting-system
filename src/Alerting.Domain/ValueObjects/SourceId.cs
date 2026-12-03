
namespace Alerting.Domain.ValueObjects;

public record SourceId
{
    public string Value { get; }

    private SourceId(string value)
    {
        Value = value;
    }

    public static SourceId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Source ID cannot be empty.");

        return new SourceId(value.Trim());
    }

    public override string ToString() => Value;
}
