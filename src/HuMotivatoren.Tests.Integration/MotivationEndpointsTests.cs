using System.Net;
using System.Net.Http.Json;
using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HuMotivatoren.Tests.Integration;

public class MotivationEndpointsTests : IClassFixture<FakeMotivationWebApplicationFactory>
{
    private readonly FakeMotivationWebApplicationFactory _factory;

    public MotivationEndpointsTests(FakeMotivationWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostApiMotivate_Returns200_WithHeadlineAndFacts()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/motivate",
            new MotivationRequest("hackathon med avdelingen"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<MotivationResponse>();
        Assert.NotNull(body);
        Assert.Contains("hackathon", body!.Headline);
        Assert.NotEmpty(body.Facts);
        Assert.NotEmpty(body.Suggestions);
    }
}

/// <summary>
/// WebApplicationFactory variant that swaps the real Azure-backed service for a
/// deterministic fake so tests never touch the network and don't need real
/// Azure credentials in the environment.
/// </summary>
public sealed class FakeMotivationWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IMotivationService>();
            services.AddSingleton<IMotivationService, FakeMotivationService>();
        });
    }
}

internal sealed class FakeMotivationService : IMotivationService
{
    public Task<MotivationResponse> MotivateAsync(MotivationRequest request, CancellationToken ct = default)
    {
        var task = MotivationPrompt.ResolveTask(request.Task);
        var response = new MotivationResponse(
            Headline: $"Tid for å knuse: {task}",
            Pep: "Fake peptalk — du klarer det!",
            Facts: new[] { "Fake fakta 1", "Fake fakta 2" },
            Suggestions: new[] { "Fake forslag 1", "Fake forslag 2" });
        return Task.FromResult(response);
    }
}
