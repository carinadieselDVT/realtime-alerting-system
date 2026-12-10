using Alerting.Application.Abstractions;

namespace Alerting.Infrastructure.Services;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}