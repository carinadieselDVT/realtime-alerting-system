
namespace Alerting.Application.Features.Alerts.AcknowledgeAlert;

public record AcknowledgeAlertCommand(
    Guid AlertId,
    string AcknowledgedBy);
