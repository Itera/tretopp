using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Tests.Unit;

public class MotivationServiceTests
{
    [Fact]
    public void Motivate_ReturnsHeadlineContainingTheTask()
    {
        var service = new MotivationService();

        var result = service.Motivate(new MotivationRequest("spille fotball"));

        Assert.Contains("spille fotball", result.Headline);
    }

    [Fact]
    public void Motivate_ReturnsNonEmptyFactsAndSuggestions()
    {
        var service = new MotivationService();

        var result = service.Motivate(new MotivationRequest("lese nyheter"));

        Assert.NotEmpty(result.Facts);
        Assert.NotEmpty(result.Suggestions);
        Assert.False(string.IsNullOrWhiteSpace(result.Pep));
    }

    [Fact]
    public void Motivate_WithEmptyTask_FallsBackToDefaultPhrase()
    {
        var service = new MotivationService();

        var result = service.Motivate(new MotivationRequest("  "));

        Assert.Contains("whatever", result.Headline, StringComparison.OrdinalIgnoreCase);
    }
}
