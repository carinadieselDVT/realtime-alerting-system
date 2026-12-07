
using Alerting.Domain.ValueObjects;

namespace Alerting.Application.Features.Readings.ProcessMetricReading;

public record ProcessMetricReadingCommand(
    MetricReading Reading
);
