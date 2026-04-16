using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Tests.Unit;

public class PersonaPromptTests
{
    private const string Template = """
        # HuMotivatoren
        Base instructions.

        ## Dagens vær
        {{weather}}

        ---
        """;

    private static WeatherSnapshot SampleWeather() => new(
        Latitude: 59.91,
        Longitude: 10.75,
        FetchedAt: DateTimeOffset.Parse("2026-04-16T10:00:00Z"),
        Now: new WeatherNow(
            Time: DateTimeOffset.Parse("2026-04-16T10:00:00Z"),
            AirTemperatureC: 7.5,
            WindSpeedMs: 3.2,
            WindGustMs: 5.1,
            WindFromDegrees: 180,
            PrecipitationMm: 0.4,
            SymbolCode: "rain"),
        Today: new WeatherDay(
            Date: new DateOnly(2026, 4, 16),
            TemperatureMinC: 4,
            TemperatureMaxC: 10,
            TotalPrecipitationMm: 2.1,
            SymbolCode: "rain"),
        Tomorrow: new WeatherDay(
            Date: new DateOnly(2026, 4, 17),
            TemperatureMinC: 6,
            TemperatureMaxC: 12,
            TotalPrecipitationMm: 0,
            SymbolCode: "partlycloudy_day"),
        Attribution: "MET Norway");

    [Fact]
    public void BuildSystemPrompt_InterpolatesWeather()
    {
        var result = PersonaPrompt.BuildSystemPrompt(Template, personaMarkdown: null, SampleWeather());

        Assert.DoesNotContain(PersonaPrompt.WeatherPlaceholder, result);
        Assert.Contains("rain", result);
        Assert.Contains("7.5", result);           // Now temp
        Assert.Contains("4–10", result);          // Today min–max
        Assert.Contains("6–12", result);          // Tomorrow min–max
    }

    [Fact]
    public void BuildSystemPrompt_NullWeather_UsesFallbackBlock()
    {
        var result = PersonaPrompt.BuildSystemPrompt(Template, personaMarkdown: null, weather: null);

        Assert.DoesNotContain(PersonaPrompt.WeatherPlaceholder, result);
        Assert.Contains("ikke tilgjengelig", result);
    }

    [Fact]
    public void BuildSystemPrompt_AppendsPersonaMarkdown()
    {
        var persona = "## Persona: Testfigur\nDu er en testfigur.";
        var result = PersonaPrompt.BuildSystemPrompt(Template, persona, SampleWeather());

        Assert.Contains("Testfigur", result);
        Assert.Contains("Base instructions", result);
        // Persona comes after the template body.
        Assert.True(
            result.IndexOf("Testfigur", StringComparison.Ordinal)
            > result.IndexOf("Base instructions", StringComparison.Ordinal));
    }

    [Fact]
    public void BuildSystemPrompt_NoPersona_DoesNotAppendPersonaSection()
    {
        var result = PersonaPrompt.BuildSystemPrompt(Template, personaMarkdown: null, weather: null);
        Assert.DoesNotContain("## Persona: ", result);
    }

    [Fact]
    public void FormatWeather_OmitsPrecipitationWhenZero()
    {
        var dry = SampleWeather() with
        {
            Now = new WeatherNow(
                Time: DateTimeOffset.Parse("2026-04-16T10:00:00Z"),
                AirTemperatureC: 7.5,
                WindSpeedMs: 3.2,
                WindGustMs: 5.1,
                WindFromDegrees: 180,
                PrecipitationMm: 0,
                SymbolCode: "clearsky_day"),
        };
        var block = PersonaPrompt.FormatWeather(dry);

        // Only "Nå" line should be dry here; Today/Tomorrow still carry their own rain fields.
        var firstLine = block.Split('\n')[0];
        Assert.DoesNotContain("nedbør", firstLine);
    }
}
