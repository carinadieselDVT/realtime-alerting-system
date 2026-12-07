
namespace Alerting.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
}
