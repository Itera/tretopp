namespace HuMotivatoren.Core.Models;

public sealed record WeatherNow(
    DateTimeOffset Time,
    double AirTemperatureC,
    double WindSpeedMs,
    double? WindGustMs,
    int    WindFromDegrees,
    double? PrecipitationMm,
    string SymbolCode);

public sealed record WeatherDay(
    DateOnly Date,
    double TemperatureMinC,
    double TemperatureMaxC,
    double TotalPrecipitationMm,
    string SymbolCode);   // representative symbol for the day (entry closest to 12:00 UTC)

public sealed record WeatherSnapshot(
    double Latitude,
    double Longitude,
    DateTimeOffset FetchedAt,
    WeatherNow  Now,
    WeatherDay  Today,
    WeatherDay  Tomorrow,
    string      Attribution);
