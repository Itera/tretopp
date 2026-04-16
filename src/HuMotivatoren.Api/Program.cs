using HuMotivatoren.Api.Endpoints;
using HuMotivatoren.Api.Status;
using HuMotivatoren.Core.Services;
using HuMotivatoren.Core.Status;

var builder = WebApplication.CreateBuilder(args);

var logger = LoggerFactory.Create(lb => lb.AddConsole()).CreateLogger("Startup");
logger.LogInformation("Starting HuMotivatoren API — Environment: {Env}", builder.Environment.EnvironmentName);

builder.Services.AddScoped<MotivationService>();
builder.Services.AddOpenApi();

builder.Services.AddSingleton(new StartupInfo(DateTimeOffset.UtcNow));
builder.Services.AddSingleton<IStatusCheck, ApiCheck>();
builder.Services.AddSingleton<IStatusCheck, DatabaseCheck>();
builder.Services.AddSingleton<IStatusCheck, MotivationServiceCheck>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapMotivationEndpoints();
app.MapStatusEndpoints();

app.MapFallbackToFile("index.html");

logger.LogInformation("HuMotivatoren API ready");
app.Run();

// Expose for WebApplicationFactory in integration tests
public partial class Program { }
