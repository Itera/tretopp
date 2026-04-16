using HuMotivatoren.Core.Status;

namespace HuMotivatoren.Tests.Unit;

public class StatusAggregatorTests
{
    [Fact]
    public void Derive_AllOk_ReturnsOk()
    {
        var checks = new[]
        {
            new StatusCheckResult("a", StatusLevel.Ok, ""),
            new StatusCheckResult("b", StatusLevel.Ok, ""),
        };

        Assert.Equal(OverallStatus.Ok, StatusAggregator.Derive(checks));
    }

    [Fact]
    public void Derive_NotConfigured_DoesNotDegradeOverall()
    {
        var checks = new[]
        {
            new StatusCheckResult("a", StatusLevel.Ok, ""),
            new StatusCheckResult("b", StatusLevel.NotConfigured, ""),
        };

        Assert.Equal(OverallStatus.Ok, StatusAggregator.Derive(checks));
    }

    [Fact]
    public void Derive_AnyDegraded_ReturnsDegraded()
    {
        var checks = new[]
        {
            new StatusCheckResult("a", StatusLevel.Ok, ""),
            new StatusCheckResult("b", StatusLevel.Degraded, ""),
            new StatusCheckResult("c", StatusLevel.NotConfigured, ""),
        };

        Assert.Equal(OverallStatus.Degraded, StatusAggregator.Derive(checks));
    }

    [Fact]
    public void Derive_AnyDown_ReturnsDown_EvenWithDegraded()
    {
        var checks = new[]
        {
            new StatusCheckResult("a", StatusLevel.Degraded, ""),
            new StatusCheckResult("b", StatusLevel.Down, ""),
            new StatusCheckResult("c", StatusLevel.Ok, ""),
        };

        Assert.Equal(OverallStatus.Down, StatusAggregator.Derive(checks));
    }

    [Fact]
    public void Derive_Empty_ReturnsOk()
    {
        Assert.Equal(OverallStatus.Ok, StatusAggregator.Derive(Array.Empty<StatusCheckResult>()));
    }
}
