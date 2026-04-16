using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HuMotivatoren.Tests.Integration;

/// <summary>
/// WebApplicationFactory variant that swaps both the Azure-backed motivation service
/// and the met.no-backed weather service for deterministic fakes. Used by all
/// integration tests so they never hit the network or require real credentials.
/// </summary>
public sealed class FakeWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IMotivationService>();
            services.AddSingleton<IMotivationService, FakeMotivationService>();

            services.RemoveAll<IWeatherService>();
            services.AddSingleton<IWeatherService, FakeWeatherService>();
        });
    }
}

internal sealed class FakeWeatherService : IWeatherService
{
    public Task<WeatherSnapshot> GetAsync(double latitude, double longitude, CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var tomorrow = today.AddDays(1);

        var snapshot = new WeatherSnapshot(
            Latitude: latitude,
            Longitude: longitude,
            FetchedAt: now,
            Now: new WeatherNow(now, 7.2, 3.1, 5.4, 210, 0.2, "partlycloudy_day"),
            Today: new WeatherDay(today, 3.0, 8.5, 0.3, "partlycloudy_day"),
            Tomorrow: new WeatherDay(tomorrow, 6.0, 10.0, 4.0, "rain"),
            Attribution: "Weather data from MET Norway (CC BY 4.0)");

        return Task.FromResult(snapshot);
    }
}
