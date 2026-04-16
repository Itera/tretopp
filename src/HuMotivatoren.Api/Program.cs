using System.Net.Http.Headers;
using HuMotivatoren.Api.Endpoints;
using HuMotivatoren.Api.Status;
using HuMotivatoren.Core.Options;
using HuMotivatoren.Core.Services;
using HuMotivatoren.Core.Status;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Load .env from the nearest ancestor directory (walks up so `dotnet run` works
// regardless of cwd). Development only — prod/containers pass env vars directly.
if (builder.Environment.IsDevelopment())
{
    DotNetEnv.Env.TraversePath().Load();
}

// Pull env vars into configuration so the usual ["KEY"] indexer works.
builder.Configuration.AddEnvironmentVariables();

var logger = LoggerFactory.Create(lb => lb.AddConsole()).CreateLogger("Startup");
logger.LogInformation("Starting HuMotivatoren API — Environment: {Env}", builder.Environment.EnvironmentName);

var azureOpts = new AzureOpenAiOptions
{
    Endpoint   = builder.Configuration["AZURE_OPENAI_ENDPOINT"]    ?? "",
    Deployment = builder.Configuration["AZURE_OPENAI_DEPLOYMENT"]  ?? "",
    ApiVersion = builder.Configuration["AZURE_OPENAI_API_VERSION"] ?? "",
    ApiKey     = builder.Configuration["AZURE_OPENAI_API_KEY"]     ?? "",
};
builder.Services.AddSingleton(azureOpts);

// Persona markdown files live next to the binary (see Content include in the
// csproj). PERSONAS_PATH env var lets ops point elsewhere if needed.
var personaOpts = new PersonaOptions
{
    PersonasPath = builder.Configuration["PERSONAS_PATH"]
        ?? Path.Combine(AppContext.BaseDirectory, "personas"),
};
builder.Services.AddSingleton(personaOpts);
builder.Services.AddSingleton<PersonaFileLoader>();

// Scoped because it depends on IWeatherService (typed HttpClient, transient).
// A singleton here would capture one HttpClient and defeat the factory's
// handler-rotation.
builder.Services.AddScoped<IMotivationService, AzureOpenAiMotivationService>();
builder.Services.AddScoped<IWeatherCommentService, AzureOpenAiWeatherCommentService>();

// TimeProvider is used by the weather service cache and the weather status check.
builder.Services.TryAddSingleton(TimeProvider.System);

// met.no requires a meaningful User-Agent — anonymous or generic values get blocked.
builder.Services.AddHttpClient<IWeatherService, MetNoWeatherService>(c =>
{
    c.BaseAddress = new Uri("https://api.met.no/weatherapi/locationforecast/2.0/");
    c.DefaultRequestHeaders.UserAgent.ParseAdd(MetNoWeatherService.UserAgent);
    c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    c.Timeout = TimeSpan.FromSeconds(10);
});

var origins = (builder.Configuration["ALLOWED_ORIGINS"] ?? "")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddOpenApi();

builder.Services.AddSingleton(new StartupInfo(DateTimeOffset.UtcNow));
builder.Services.AddSingleton<IStatusCheck, ApiCheck>();
builder.Services.AddSingleton<IStatusCheck, DatabaseCheck>();
builder.Services.AddSingleton<IStatusCheck, MotivationServiceCheck>();
builder.Services.AddSingleton<IStatusCheck, WeatherApiCheck>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors();

app.MapMotivationEndpoints();
app.MapStatusEndpoints();
app.MapWeatherEndpoints();
app.MapWeatherCommentEndpoints();

app.MapFallbackToFile("index.html");

logger.LogInformation("HuMotivatoren API ready");
app.Run();

// Expose for WebApplicationFactory in integration tests
public partial class Program { }
