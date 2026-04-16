using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using HuMotivatoren.Core.Models;
using Microsoft.Extensions.Logging;

namespace HuMotivatoren.Core.Services;

public sealed class WeatherApiException : Exception
{
    public WeatherApiException(string message) : base(message) { }
    public WeatherApiException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Calls MET Norway's locationforecast/2.0/compact endpoint and caches per-coord
/// responses in-memory. Honours the service's Last-Modified / Expires convention:
/// before the Expires time we serve from cache, after it we conditionally re-fetch
/// with If-Modified-Since. The MET API returns 403 for requests that either lack
/// a proper User-Agent or that send coordinates with more than 4 decimals — callers
/// never need to worry about that, the service truncates before issuing the request.
///
/// Response shape (GeoJSON, only the bits we read):
///   properties.timeseries[].time                                  (ISO-8601 UTC)
///   properties.timeseries[].data.instant.details.air_temperature  (°C)
///   properties.timeseries[].data.instant.details.wind_speed       (m/s)
///   properties.timeseries[].data.instant.details.wind_from_direction (deg)
///   properties.timeseries[].data.instant.details.wind_speed_of_gust  (m/s, optional)
///   properties.timeseries[].data.next_1_hours.details.precipitation_amount (mm, optional)
///   properties.timeseries[].data.next_1_hours.summary.symbol_code (e.g. "cloudy")
///   properties.timeseries[].data.next_6_hours.summary.symbol_code (fallback)
/// </summary>
public sealed class MetNoWeatherService : IWeatherService
{
    // RFC 7231 product[/version] + URL-in-comment — met.no rejects generic UAs.
    // Shared here so Program.cs wires the HttpClient with the same string the
    // test suite validates.
    public const string UserAgent = "HuMotivatoren/0.1 (+https://github.com/Itera/tretopp)";

    private const string Attribution = "Weather data from MET Norway (CC BY 4.0)";

    // Day boundaries are computed in UTC — we don't try to honour the caller's
    // local tz in this iteration. Oslo is UTC+1/+2 which is usually close enough.
    private readonly HttpClient _http;
    private readonly ILogger<MetNoWeatherService> _logger;
    private readonly TimeProvider _time;

    private readonly ConcurrentDictionary<(double Lat, double Lon), CacheEntry> _cache = new();

    public MetNoWeatherService(HttpClient http, ILogger<MetNoWeatherService> logger, TimeProvider time)
    {
        _http = http;
        _logger = logger;
        _time = time;
    }

    public async Task<WeatherSnapshot> GetAsync(double latitude, double longitude, CancellationToken ct = default)
    {
        // Truncate toward zero to 4 decimals — MET returns 403 for 5+.
        var lat = Truncate4(latitude);
        var lon = Truncate4(longitude);
        var key = (lat, lon);
        var now = _time.GetUtcNow();

        _cache.TryGetValue(key, out var cached);
        if (cached is not null && cached.Expires > now)
        {
            return cached.Snapshot;
        }

        var url = $"compact?lat={lat.ToString("0.####", CultureInfo.InvariantCulture)}" +
                  $"&lon={lon.ToString("0.####", CultureInfo.InvariantCulture)}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (cached is not null && !string.IsNullOrEmpty(cached.LastModified))
        {
            // Forward the original Last-Modified string verbatim — MET is strict about format.
            request.Headers.TryAddWithoutValidation("If-Modified-Since", cached.LastModified);
        }

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        }
        catch (Exception ex) when (ex is not WeatherApiException)
        {
            throw new WeatherApiException($"met.no request failed: {ex.Message}", ex);
        }

        try
        {
            if (response.StatusCode == HttpStatusCode.NotModified && cached is not null)
            {
                var refreshed = cached with { Expires = ReadExpires(response, now) };
                _cache[key] = refreshed;
                return refreshed.Snapshot;
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                var body = await SafeReadAsync(response, ct);
                _logger.LogWarning("met.no returned 403 for lat={Lat} lon={Lon}: {Body}", lat, lon, Snippet(body));
                throw new WeatherApiException("met.no returned 403 — check User-Agent or lat/lon precision");
            }

            if ((int)response.StatusCode == 429)
            {
                var retry = response.Headers.RetryAfter?.ToString();
                _logger.LogWarning("met.no returned 429 (Retry-After: {Retry})", retry ?? "<none>");
                throw new WeatherApiException($"met.no returned 429 Too Many Requests (Retry-After: {retry ?? "none"})");
            }

            if (response.StatusCode == HttpStatusCode.NonAuthoritativeInformation)
            {
                _logger.LogWarning("met.no returned 203 — this API version is deprecated, plan a migration");
            }
            else if (!response.IsSuccessStatusCode)
            {
                var body = await SafeReadAsync(response, ct);
                _logger.LogWarning("met.no returned {Status}: {Body}", (int)response.StatusCode, Snippet(body));
                throw new WeatherApiException($"met.no returned {(int)response.StatusCode}");
            }

            var payload = await response.Content.ReadAsStringAsync(ct);
            var snapshot = Parse(payload, lat, lon, now);
            var lastModified = response.Content.Headers.LastModified is { } lm
                ? lm.UtcDateTime.ToString("R", CultureInfo.InvariantCulture)
                : response.Headers.TryGetValues("Last-Modified", out var values) ? values.FirstOrDefault() ?? "" : "";
            var expires = ReadExpires(response, now);

            _cache[key] = new CacheEntry(snapshot, lastModified, expires);
            return snapshot;
        }
        finally
        {
            response.Dispose();
        }
    }

    private static DateTimeOffset ReadExpires(HttpResponseMessage response, DateTimeOffset now)
    {
        // MET sends absolute Expires; fall back to +30m if missing or unparseable.
        if (response.Content.Headers.Expires is { } e) return e;
        if (response.Headers.TryGetValues("Expires", out var values))
        {
            var raw = values.FirstOrDefault();
            if (!string.IsNullOrEmpty(raw) && DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
            {
                return parsed;
            }
        }
        return now.AddMinutes(30);
    }

    private static double Truncate4(double v) => Math.Round(v, 4, MidpointRounding.ToZero);

    private static string Snippet(string s) =>
        string.IsNullOrEmpty(s) ? "<empty>" : s.Length <= 240 ? s : s[..240] + "…";

    private static async Task<string> SafeReadAsync(HttpResponseMessage r, CancellationToken ct)
    {
        try { return await r.Content.ReadAsStringAsync(ct); }
        catch { return ""; }
    }

    internal static WeatherSnapshot Parse(string json, double lat, double lon, DateTimeOffset fetchedAt)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("properties", out var props) ||
            !props.TryGetProperty("timeseries", out var series) ||
            series.ValueKind != JsonValueKind.Array ||
            series.GetArrayLength() == 0)
        {
            throw new WeatherApiException("met.no payload missing properties.timeseries");
        }

        var entries = series.EnumerateArray()
            .Select(ParseEntry)
            .Where(e => e is not null)
            .Cast<SeriesEntry>()
            .ToList();

        if (entries.Count == 0)
        {
            throw new WeatherApiException("met.no payload timeseries is empty after parse");
        }

        var first = entries[0];
        var now = new WeatherNow(
            Time: first.Time,
            AirTemperatureC: first.AirTemperature ?? double.NaN,
            WindSpeedMs: first.WindSpeed ?? 0,
            WindGustMs: first.WindGust,
            WindFromDegrees: (int)Math.Round(first.WindFromDirection ?? 0),
            PrecipitationMm: first.Next1hPrecipitation,
            SymbolCode: first.Next1hSymbol ?? first.Next6hSymbol ?? "unknown");

        var today = BuildDay(entries, DateOnly.FromDateTime(fetchedAt.UtcDateTime));
        var tomorrow = BuildDay(entries, DateOnly.FromDateTime(fetchedAt.UtcDateTime.AddDays(1)));

        return new WeatherSnapshot(
            Latitude: lat,
            Longitude: lon,
            FetchedAt: fetchedAt,
            Now: now,
            Today: today,
            Tomorrow: tomorrow,
            Attribution: Attribution);
    }

    private static WeatherDay BuildDay(List<SeriesEntry> entries, DateOnly date)
    {
        var onDay = entries
            .Where(e => DateOnly.FromDateTime(e.Time.UtcDateTime) == date)
            .ToList();

        if (onDay.Count == 0)
        {
            // No data for that UTC day — return a zeroed-out record rather than throw.
            return new WeatherDay(date, double.NaN, double.NaN, 0, "unknown");
        }

        var temps = onDay.Where(e => e.AirTemperature.HasValue).Select(e => e.AirTemperature!.Value).ToList();
        var min = temps.Count > 0 ? temps.Min() : double.NaN;
        var max = temps.Count > 0 ? temps.Max() : double.NaN;
        var total = onDay.Sum(e => e.Next1hPrecipitation ?? 0);

        // Representative symbol: closest to 12:00 UTC on that date.
        var noon = new DateTimeOffset(date.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
        var pick = onDay
            .Where(e => !string.IsNullOrEmpty(e.Next1hSymbol) || !string.IsNullOrEmpty(e.Next6hSymbol))
            .OrderBy(e => Math.Abs((e.Time - noon).Ticks))
            .FirstOrDefault();
        var symbol = pick?.Next1hSymbol ?? pick?.Next6hSymbol ?? onDay[0].Next1hSymbol ?? onDay[0].Next6hSymbol ?? "unknown";

        return new WeatherDay(date, min, max, total, symbol);
    }

    private static SeriesEntry? ParseEntry(JsonElement el)
    {
        if (!el.TryGetProperty("time", out var timeEl) || timeEl.ValueKind != JsonValueKind.String) return null;
        if (!DateTimeOffset.TryParse(timeEl.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var time)) return null;
        if (!el.TryGetProperty("data", out var data)) return null;

        double? airTemp = null, windSpeed = null, windDir = null, windGust = null, next1Precip = null;
        string? next1Symbol = null, next6Symbol = null;

        if (data.TryGetProperty("instant", out var instant) && instant.TryGetProperty("details", out var iDetails))
        {
            airTemp = GetDouble(iDetails, "air_temperature");
            windSpeed = GetDouble(iDetails, "wind_speed");
            windDir = GetDouble(iDetails, "wind_from_direction");
            windGust = GetDouble(iDetails, "wind_speed_of_gust");
        }
        if (data.TryGetProperty("next_1_hours", out var n1))
        {
            if (n1.TryGetProperty("details", out var n1d)) next1Precip = GetDouble(n1d, "precipitation_amount");
            if (n1.TryGetProperty("summary", out var n1s) && n1s.TryGetProperty("symbol_code", out var sc)) next1Symbol = sc.GetString();
        }
        if (data.TryGetProperty("next_6_hours", out var n6))
        {
            if (n6.TryGetProperty("summary", out var n6s) && n6s.TryGetProperty("symbol_code", out var sc)) next6Symbol = sc.GetString();
        }

        return new SeriesEntry(time, airTemp, windSpeed, windDir, windGust, next1Precip, next1Symbol, next6Symbol);
    }

    private static double? GetDouble(JsonElement el, string name)
    {
        if (!el.TryGetProperty(name, out var v)) return null;
        return v.ValueKind switch
        {
            JsonValueKind.Number => v.GetDouble(),
            _ => null,
        };
    }

    private sealed record SeriesEntry(
        DateTimeOffset Time,
        double? AirTemperature,
        double? WindSpeed,
        double? WindFromDirection,
        double? WindGust,
        double? Next1hPrecipitation,
        string? Next1hSymbol,
        string? Next6hSymbol);

    private sealed record CacheEntry(WeatherSnapshot Snapshot, string LastModified, DateTimeOffset Expires);
}
