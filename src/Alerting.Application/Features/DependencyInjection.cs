
using Alerting.Application.Features.Readings.ProcessMetricReading;
using Alerting.Application.Features.Alerts.AcknowledgeAlert;
using Alerting.Application.Features.Alerts.ResolveAlert;
using Alerting.Application.Features.Alerts.GetAlerts;
using Alerting.Application.Features.AlertRules.CreateAlertRule;
using Alerting.Application.Features.AlertRules.UpdateAlertRule;
using Alerting.Application.Features.AlertRules.DeactivateAlertRule;
using Alerting.Application.Features.AlertRules.GetAlertRules;
using Microsoft.Extensions.DependencyInjection;

namespace Alerting.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ProcessMetricReadingHandler>();

        services.AddScoped<AcknowledgeAlertHandler>();
        services.AddScoped<ResolveAlertHandler>();
        services.AddScoped<GetAlertsHandler>();

        services.AddScoped<CreateAlertRuleHandler>();
        services.AddScoped<UpdateAlertRuleHandler>();
        services.AddScoped<DeactivateAlertRuleHandler>();
        services.AddScoped<GetAlertRulesHandler>();

        return services;
    }
}
