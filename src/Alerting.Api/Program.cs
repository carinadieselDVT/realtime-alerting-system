using Alerting.Application;
using Alerting.Infrastructure;
using Alerting.Infrastructure.Notifications.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var frontendOrigin = builder.Configuration["FrontendOrigin"] ?? "http://localhost:4200";
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(frontendOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

var app = builder.Build();

app.UseCors();

app.MapHub<AlertHub>("/hubs/alerts");

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    service = "Alerting.Api"
}));

app.Run();

public partial class Program { }
