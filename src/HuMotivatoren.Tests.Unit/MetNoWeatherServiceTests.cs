using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using HuMotivatoren.Core.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace HuMotivatoren.Tests.Unit;

public class MetNoWeatherServiceTests
{
    // Small but realistic locationforecast/compact payload. "now" is 2026-04-16T12:00Z,
    // with entries on today (16th) and tomorrow (17th).
    private const string SamplePayload = """
    {
      "type": "Feature",
      "geometry": { "type": "Point", "coordinates": [10.7522, 59.9139, 0] },
      "properties": {
        "meta": { "updated_at": "2026-04-16T11:45:00Z", "units": {} },
        "timeseries": [
          {
            "time": "2026-04-16T12:00:00Z",
            "data": {
              "instant": { "details": {
                "air_temperature": 7.2,
                "wind_speed": 3.1,
                "wind_from_direction": 210,
                "wind_speed_of_gust": 5.4
              }},
              "next_1_hours": {
                "summary": { "symbol_code": "partlycloudy_day" },
                "details": { "precipitation_amount": 0.2 }
              },
              "next_6_hours": {
                "summary": { "symbol_code": "cloudy" },
                "details": { "precipitation_amount": 0.5 }
              }
            }
          },
          {
            "time": "2026-04-16T13:00:00Z",
            "data": {
              "instant": { "details": {
                "air_temperature": 8.5,
                "wind_speed": 3.0,
                "wind_from_direction": 215
              }},
              "next_1_hours": {
                "summary": { "symbol_code": "cloudy" },
                "details": { "precipitation_amount": 0.1 }
              }
            }
          },
          {
            "time": "2026-04-16T23:00:00Z",
            "data": {
              "instant": { "details": {
                "air_temperature": 3.0,
                "wind_speed": 2.0,
                "wind_from_direction": 200
              }},
              "next_1_hours": {
                "summary": { "symbol_code": "clearsky_night" },
                "details": { "precipitation_amount": 0.0 }
              }
            }
          },
          {
            "time": "2026-04-17T12:00:00Z",
            "data": {
              "instant": { "details": {
                "air_temperature": 10.0,
                "wind_speed": 4.0,
                "wind_from_direction": 180
              }},
              "next_1_hours": {
                "summary": { "symbol_code": "rain" },
                "details": { "precipitation_amount": 1.2 }
              }
            }
          },
          {
            "time": "2026-04-17T18:00:00Z",
            "data": {
              "instant": { "details": {
                "air_temperature": 6.0,
                "wind_speed": 3.5,
                "wind_from_direction": 170
              }},
              "next_1_hours": {
                "summary": { "symbol_code": "heavyrain" },
                "details": { "precipitation_amount": 2.8 }
              }
            }
          }
        ]
      }
    }
    """;

    private const string LastModified = "Thu, 16 Apr 2026 11:45:00 GMT";

    private static MetNoWeatherService Build(
        out TestHttpMessageHandler handler,
        out TestTimeProvider time,
        DateTimeOffset? initialNow = null)
    {
        handler = new TestHttpMessageHandler();
        time = new TestTimeProvider(initialNow ?? DateTimeOffset.Parse("2026-04-16T12:00:00Z", CultureInfo.InvariantCulture));
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://api.met.no/weatherapi/locationforecast/2.0/") };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("HuMotivatoren-test/0.1");
        return new MetNoWeatherService(http, NullLogger<MetNoWeatherService>.Instance, time);
    }

    private static HttpResponseMessage Ok(string body, string lastModified, DateTimeOffset expires)
    {
        var msg = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        msg.Content.Headers.LastModified = DateTimeOffset.Parse(lastModified, CultureInfo.InvariantCulture);
        msg.Content.Headers.Expires = expires;
        return msg;
    }

    [Fact]
    public void UserAgent_Constant_Parses_Per_Rfc7231()
    {
        // Regression guard: met.no 403s anonymous UAs, and ParseAdd throws at
        // HttpClient-construction time (not at test time via FakeHttpMessageHandler),
        // so live-boot is the only thing that would otherwise catch a bad string.
        using var client = new HttpClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd(MetNoWeatherService.UserAgent);
        Assert.NotEmpty(client.DefaultRequestHeaders.UserAgent);
    }

    [Fact]
    public async Task Parses_Now_Fields()
    {
        var service = Build(out var handler, out _);
        handler.Respond(_ => Ok(SamplePayload, LastModified, DateTimeOffset.Parse("2026-04-16T12:30:00Z", CultureInfo.InvariantCulture)));

        var snapshot = await service.GetAsync(59.9139, 10.7522);

        Assert.Equal(7.2, snapshot.Now.AirTemperatureC, 3);
        Assert.Equal("partlycloudy_day", snapshot.Now.SymbolCode);
        Assert.Equal(3.1, snapshot.Now.WindSpeedMs, 3);
        Assert.Equal(5.4, snapshot.Now.WindGustMs!.Value, 3);
        Assert.Equal(210, snapshot.Now.WindFromDegrees);
        Assert.Equal(0.2, snapshot.Now.PrecipitationMm!.Value, 3);
        Assert.Contains("MET Norway", snapshot.Attribution);
    }

    [Fact]
    public async Task Computes_Today_MinMax_And_TotalPrecipitation()
    {
        var service = Build(out var handler, out _);
        handler.Respond(_ => Ok(SamplePayload, LastModified, DateTimeOffset.Parse("2026-04-16T12:30:00Z", CultureInfo.InvariantCulture)));

        var snapshot = await service.GetAsync(59.9139, 10.7522);

        // Today (2026-04-16) entries have air temps 7.2, 8.5, 3.0 → min 3.0, max 8.5
        Assert.Equal(3.0, snapshot.Today.TemperatureMinC, 3);
        Assert.Equal(8.5, snapshot.Today.TemperatureMaxC, 3);
        // Precip sums: 0.2 + 0.1 + 0.0 = 0.3
        Assert.Equal(0.3, snapshot.Today.TotalPrecipitationMm, 3);
        // Closest to 12:00 UTC is the 12:00 entry itself.
        Assert.Equal("partlycloudy_day", snapshot.Today.SymbolCode);
    }

    [Fact]
    public async Task Computes_Tomorrow_Using_Correct_Day_Boundary()
    {
        var service = Build(out var handler, out _);
        handler.Respond(_ => Ok(SamplePayload, LastModified, DateTimeOffset.Parse("2026-04-16T12:30:00Z", CultureInfo.InvariantCulture)));

        var snapshot = await service.GetAsync(59.9139, 10.7522);

        Assert.Equal(new DateOnly(2026, 4, 17), snapshot.Tomorrow.Date);
        // Tomorrow entries: 10.0 and 6.0 → min 6.0 max 10.0, precip 1.2 + 2.8 = 4.0
        Assert.Equal(6.0, snapshot.Tomorrow.TemperatureMinC, 3);
        Assert.Equal(10.0, snapshot.Tomorrow.TemperatureMaxC, 3);
        Assert.Equal(4.0, snapshot.Tomorrow.TotalPrecipitationMm, 3);
        // Closest to noon UTC is the 12:00 entry → rain.
        Assert.Equal("rain", snapshot.Tomorrow.SymbolCode);
    }

    [Fact]
    public async Task Truncates_Coordinates_To_4_Decimals_In_Request()
    {
        var service = Build(out var handler, out _);
        handler.Respond(_ => Ok(SamplePayload, LastModified, DateTimeOffset.Parse("2026-04-16T12:30:00Z", CultureInfo.InvariantCulture)));

        await service.GetAsync(59.91395, 10.75225);

        Assert.Single(handler.Requests);
        var url = handler.Requests[0].RequestUri!.ToString();
        // Math.Round(..., 4, MidpointRounding.ToZero) truncates toward zero:
        //   59.91395 → 59.9139, 10.75225 → 10.7522
        Assert.Contains("lat=59.9139", url);
        Assert.Contains("lon=10.7522", url);
        Assert.DoesNotContain("59.91395", url);
        Assert.DoesNotContain("10.75225", url);
    }

    [Fact]
    public async Task Cache_Hit_Avoids_Second_Http_Request()
    {
        var service = Build(out var handler, out var time);
        handler.Respond(_ => Ok(SamplePayload, LastModified, time.GetUtcNow().AddMinutes(30)));

        _ = await service.GetAsync(59.9139, 10.7522);
        // Advance 5 minutes — still within the 30m expiry window.
        time.Advance(TimeSpan.FromMinutes(5));
        _ = await service.GetAsync(59.9139, 10.7522);

        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Conditional_Refetch_Uses_IfModifiedSince_And_Serves_Cache_On_304()
    {
        var service = Build(out var handler, out var time);

        handler.Respond(req =>
        {
            if (handler.Requests.Count == 1)
            {
                // First call: full payload with Last-Modified and near-immediate Expires.
                return Ok(SamplePayload, LastModified, time.GetUtcNow().AddMinutes(1));
            }
            // Second call: expect If-Modified-Since, return 304 with refreshed Expires.
            Assert.True(req.Headers.Contains("If-Modified-Since"));
            var header = string.Join(",", req.Headers.GetValues("If-Modified-Since"));
            Assert.Equal(LastModified, header);
            var notModified = new HttpResponseMessage(HttpStatusCode.NotModified);
            notModified.Content = new StringContent("");
            notModified.Content.Headers.Expires = time.GetUtcNow().AddMinutes(30);
            return notModified;
        });

        var first = await service.GetAsync(59.9139, 10.7522);
        // Advance past the 1-minute Expires.
        time.Advance(TimeSpan.FromMinutes(2));
        var second = await service.GetAsync(59.9139, 10.7522);

        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(first.Now.AirTemperatureC, second.Now.AirTemperatureC);
        Assert.Equal(first.Attribution, second.Attribution);
    }
}

internal sealed class TestHttpMessageHandler : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = new();
    private Func<HttpRequestMessage, HttpResponseMessage> _responder = _ => new HttpResponseMessage(HttpStatusCode.OK);

    public void Respond(Func<HttpRequestMessage, HttpResponseMessage> responder) => _responder = responder;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return Task.FromResult(_responder(request));
    }
}

internal sealed class TestTimeProvider : TimeProvider
{
    private DateTimeOffset _now;
    public TestTimeProvider(DateTimeOffset now) => _now = now;
    public override DateTimeOffset GetUtcNow() => _now;
    public void Advance(TimeSpan delta) => _now = _now.Add(delta);
}
