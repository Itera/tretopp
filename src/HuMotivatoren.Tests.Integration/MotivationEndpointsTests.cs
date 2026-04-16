using System.Net;
using System.Net.Http.Json;
using HuMotivatoren.Core.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HuMotivatoren.Tests.Integration;

public class MotivationEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MotivationEndpointsTests(WebApplicationFactory<Program> factory)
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
