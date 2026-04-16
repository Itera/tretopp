using HuMotivatoren.Core.Services;
using HuMotivatoren.Core.Status;

namespace HuMotivatoren.Api.Status;

/// <summary>
/// Probes the MET locationforecast integration using a fixed Oslo coordinate.
/// Relies on the outer 2s per-check timeout enforced by StatusEndpoints —
/// when the cache is warm this returns near-instantly, when it's cold it
/// issues a real HTTP request and can time out, which the outer handler maps
/// to "degraded".
/// </summary>
public sealed class WeatherApiCheck : IStatusCheck
{
    private const double OsloLat = 59.9139;
    private const double OsloLon = 10.7522;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TimeProvider _time;

    public WeatherApiCheck(IServiceScopeFactory scopeFactory, TimeProvider time)
    {
        _scopeFactory = scopeFactory;
        _time = time;
    }

    public string Name => "weather";

    public async Task<StatusCheckResult> CheckAsync(CancellationToken ct)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IWeatherService>();
            var snapshot = await service.GetAsync(OsloLat, OsloLon, ct);

            var ageSeconds = (_time.GetUtcNow() - snapshot.FetchedAt).TotalSeconds;
            var detail = $"MET locationforecast OK (fetchedAt {snapshot.FetchedAt:O}, age {ageSeconds:F0}s)";
            return new StatusCheckResult(Name, StatusLevel.Ok, detail);
        }
        catch (WeatherApiException ex)
        {
            return new StatusCheckResult(Name, StatusLevel.Degraded, ex.Message);
        }
        catch (OperationCanceledException)
        {
            throw; // let the outer handler translate this into a degraded "timed out"
        }
        catch (Exception ex)
        {
            return new StatusCheckResult(Name, StatusLevel.Down, $"weather probe failed: {ex.Message}");
        }
    }
}
