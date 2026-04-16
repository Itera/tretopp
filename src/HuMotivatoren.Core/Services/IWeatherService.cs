using HuMotivatoren.Core.Models;

namespace HuMotivatoren.Core.Services;

public interface IWeatherService
{
    Task<WeatherSnapshot> GetAsync(double latitude, double longitude, CancellationToken ct = default);
}
