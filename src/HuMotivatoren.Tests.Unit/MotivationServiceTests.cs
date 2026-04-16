using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Tests.Unit;

/// <summary>
/// Covers the pure prompt/parse helpers used by AzureOpenAiMotivationService.
/// Tests stay offline — no Azure client is constructed.
/// </summary>
public class MotivationServiceTests
{
    [Fact]
    public void ResolveTask_TrimsAndReturnsInput()
    {
        Assert.Equal("spille fotball", MotivationPrompt.ResolveTask("  spille fotball  "));
    }

    [Fact]
    public void ResolveTask_EmptyOrWhitespace_FallsBackToDefaultPhrase()
    {
        Assert.Equal(MotivationPrompt.DefaultTaskFallback, MotivationPrompt.ResolveTask("  "));
        Assert.Equal(MotivationPrompt.DefaultTaskFallback, MotivationPrompt.ResolveTask(null));
        Assert.Contains("whatever", MotivationPrompt.DefaultTaskFallback, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void BuildUserContent_ContainsTaskOnly()
    {
        var noPersona = MotivationPrompt.BuildUserContent(new MotivationRequest("lese nyheter"));
        Assert.Contains("lese nyheter", noPersona);
        Assert.DoesNotContain("Persona", noPersona);

        var withPersona = MotivationPrompt.BuildUserContent(new MotivationRequest("lese nyheter", "chuck-norris"));
        Assert.Contains("lese nyheter", withPersona);
        Assert.DoesNotContain("chuck-norris", withPersona);
    }

    [Fact]
    public void GetSystemPrompt_KnownPersonas_ContainPersonaCharacter()
    {
        Assert.Contains("Chuck Norris", MotivationPrompt.GetSystemPrompt("chuck-norris"));
        Assert.Contains("utvikler", MotivationPrompt.GetSystemPrompt("developer"), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Kong Harald", MotivationPrompt.GetSystemPrompt("norwegian-king"));
    }

    [Fact]
    public void GetSystemPrompt_UnknownPersona_ReturnsFallback()
    {
        var prompt = MotivationPrompt.GetSystemPrompt(null);
        Assert.Contains("HuMotivatoren", prompt);

        var unknown = MotivationPrompt.GetSystemPrompt("something-random");
        Assert.Contains("HuMotivatoren", unknown);
    }

    [Fact]
    public void ParseResponse_DeserializesWellFormedJson()
    {
        const string json = """
            {
              "headline": "Tid for å knuse: spille fotball",
              "pep": "Du er klar!",
              "facts": ["Fakta 1", "Fakta 2"],
              "suggestions": ["Forslag 1", "Forslag 2"]
            }
            """;

        var result = MotivationPrompt.ParseResponse(json);

        Assert.Contains("spille fotball", result.Headline);
        Assert.False(string.IsNullOrWhiteSpace(result.Pep));
        Assert.Equal(2, result.Facts.Count);
        Assert.Equal(2, result.Suggestions.Count);
    }

    [Fact]
    public void ParseResponse_MissingHeadline_Throws()
    {
        const string json = """
            {
              "pep": "Noe",
              "facts": ["a", "b"],
              "suggestions": ["c", "d"]
            }
            """;

        Assert.Throws<InvalidOperationException>(() => MotivationPrompt.ParseResponse(json));
    }

    [Fact]
    public void ParseResponse_EmptyString_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => MotivationPrompt.ParseResponse(""));
    }
}
