using System.Net;
using System.Net.Http.Json;
using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Tests.Integration;

public class MotivationEndpointsTests : IClassFixture<FakeWebApplicationFactory>
{
    private readonly FakeWebApplicationFactory _factory;

    public MotivationEndpointsTests(FakeWebApplicationFactory factory)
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
