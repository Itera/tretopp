using System.Net;
using System.Net.Http.Json;
using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HuMotivatoren.Tests.Integration;

public class WeatherCommentEndpointsTests : IClassFixture<WeatherCommentWebApplicationFactory>
{
    private readonly WeatherCommentWebApplicationFactory _factory;

    public WeatherCommentEndpointsTests(WeatherCommentWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetApiWeatherComment_Oslo_Returns200_WithCommentAndAttribution()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(
            "/api/weather-comment?persona=developer&lat=59.9139&lon=10.7522");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<WeatherCommentResponse>();
        Assert.NotNull(body);
        Assert.Contains("developer", body!.Comment);
        Assert.Equal("Fake MET Norway attribution", body.Attribution);
    }

    [Fact]
    public async Task GetApiWeatherComment_NoPersona_StillReturns200()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/weather-comment?lat=59.9139&lon=10.7522");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<WeatherCommentResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body!.Comment));
    }

    [Fact]
    public async Task GetApiWeatherComment_OutOfRangeLat_Returns400()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/weather-comment?lat=999&lon=0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

/// <summary>
/// Dedicated factory for weather-comment endpoint tests. Swaps the Azure-backed
/// comment service and the met.no-backed weather service for deterministic
/// fakes so the tests never hit the network.
/// </summary>
public sealed class WeatherCommentWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IWeatherCommentService>();
            services.AddSingleton<IWeatherCommentService, FakeWeatherCommentService>();

            services.RemoveAll<IWeatherService>();
            services.AddSingleton<IWeatherService, FakeWeatherService>();

            // Motivation service is not used by these tests, but the registered
            // Azure-backed one requires env vars to construct. Swap it out so
            // the host can boot cleanly.
            services.RemoveAll<IMotivationService>();
            services.AddSingleton<IMotivationService, FakeMotivationService>();
        });
    }
}

internal sealed class FakeWeatherCommentService : IWeatherCommentService
{
    public Task<WeatherCommentResponse> CommentAsync(WeatherCommentRequest request, CancellationToken ct = default)
    {
        var persona = string.IsNullOrWhiteSpace(request.Persona) ? "nøytral" : request.Persona!;
        return Task.FromResult(new WeatherCommentResponse(
            Comment: $"Fake værnikk fra {persona} på {request.Lat:0.##},{request.Lon:0.##}.",
            Attribution: "Fake MET Norway attribution"));
    }
}
