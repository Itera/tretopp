using HuMotivatoren.Api.Endpoints;
using HuMotivatoren.Core.Services;

var builder = WebApplication.CreateBuilder(args);

var logger = LoggerFactory.Create(lb => lb.AddConsole()).CreateLogger("Startup");
logger.LogInformation("Starting HuMotivatoren API — Environment: {Env}", builder.Environment.EnvironmentName);

builder.Services.AddScoped<MotivationService>();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapMotivationEndpoints();

app.MapFallbackToFile("index.html");

logger.LogInformation("HuMotivatoren API ready");
app.Run();

// Expose for WebApplicationFactory in integration tests
public partial class Program { }
