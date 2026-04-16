using System.Net;
using System.Text.Json;

namespace HuMotivatoren.Tests.Integration;

public class WeatherEndpointsTests : IClassFixture<FakeWebApplicationFactory>
{
    private readonly FakeWebApplicationFactory _factory;

    public WeatherEndpointsTests(FakeWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetApiWeather_Oslo_Returns200_WithExpectedShape()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/weather?lat=59.9139&lon=10.7522");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Equal(59.9139, root.GetProperty("latitude").GetDouble(), 4);
        Assert.Equal(10.7522, root.GetProperty("longitude").GetDouble(), 4);

        Assert.True(root.TryGetProperty("fetchedAt", out _));
        Assert.Equal("Weather data from MET Norway (CC BY 4.0)", root.GetProperty("attribution").GetString());

        var now = root.GetProperty("now");
        Assert.True(now.TryGetProperty("time", out _));
        Assert.Equal(7.2, now.GetProperty("airTemperatureC").GetDouble(), 3);
        Assert.Equal("partlycloudy_day", now.GetProperty("symbolCode").GetString());
        Assert.Equal(210, now.GetProperty("windFromDegrees").GetInt32());

        var today = root.GetProperty("today");
        Assert.True(today.TryGetProperty("date", out _));
        Assert.Equal(3.0, today.GetProperty("temperatureMinC").GetDouble(), 3);
        Assert.Equal(8.5, today.GetProperty("temperatureMaxC").GetDouble(), 3);

        var tomorrow = root.GetProperty("tomorrow");
        Assert.Equal(6.0, tomorrow.GetProperty("temperatureMinC").GetDouble(), 3);
        Assert.Equal(10.0, tomorrow.GetProperty("temperatureMaxC").GetDouble(), 3);
        Assert.Equal("rain", tomorrow.GetProperty("symbolCode").GetString());
    }

    [Fact]
    public async Task GetApiWeather_OutOfRangeLat_Returns400()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/weather?lat=999&lon=0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
