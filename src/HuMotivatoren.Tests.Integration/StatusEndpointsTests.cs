using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HuMotivatoren.Tests.Integration;

public class StatusEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public StatusEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetApiStatus_Returns200_WithExpectedShape()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/status");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Equal("ok", root.GetProperty("overall").GetString());

        var version = root.GetProperty("version").GetString();
        Assert.False(string.IsNullOrWhiteSpace(version));

        Assert.True(root.TryGetProperty("environment", out _));
        Assert.True(root.TryGetProperty("startedAt", out _));
        Assert.True(root.TryGetProperty("uptimeSeconds", out _));

        var checks = root.GetProperty("checks");
        Assert.Equal(JsonValueKind.Array, checks.ValueKind);

        var byName = checks.EnumerateArray()
            .ToDictionary(c => c.GetProperty("name").GetString()!, c => c);

        Assert.Contains("api", byName.Keys);
        Assert.Contains("database", byName.Keys);
        Assert.Contains("motivation", byName.Keys);

        Assert.Equal("ok", byName["api"].GetProperty("status").GetString());
        Assert.Equal("not_configured", byName["database"].GetProperty("status").GetString());
        Assert.Equal("ok", byName["motivation"].GetProperty("status").GetString());
    }
}
