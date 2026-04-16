using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Services;

namespace HuMotivatoren.Tests.Unit;

public class WeatherCommentPromptTests
{
    private const string WeatherTemplate = """
        # HuMotivatoren — Værnikk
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
    public void BuildSystemPrompt_InterpolatesWeather_AndAppendsPersona_ForWeatherTemplate()
    {
        // The weather-comment flow reuses PersonaPrompt.BuildSystemPrompt with
        // the system-weather.md template. Verify the composition is sound.
        var persona = "## Persona: Testfigur\nDu er en testfigur.";
        var result = PersonaPrompt.BuildSystemPrompt(WeatherTemplate, persona, SampleWeather());

        Assert.DoesNotContain(PersonaPrompt.WeatherPlaceholder, result);
        Assert.Contains("rain", result);
        Assert.Contains("7.5", result);
        Assert.Contains("Testfigur", result);
        // Persona comes after the template body.
        Assert.True(
            result.IndexOf("Testfigur", StringComparison.Ordinal)
            > result.IndexOf("Base instructions", StringComparison.Ordinal));
    }

    [Fact]
    public void BuildSystemPrompt_NullWeather_UsesFallbackBlock_ForWeatherTemplate()
    {
        var result = PersonaPrompt.BuildSystemPrompt(WeatherTemplate, personaMarkdown: null, weather: null);

        Assert.DoesNotContain(PersonaPrompt.WeatherPlaceholder, result);
        Assert.Contains("ikke tilgjengelig", result);
    }

    [Fact]
    public void ParseResponse_ValidJson_ReturnsTrimmedComment()
    {
        var json = "{\"comment\": \"  Sola titter fram, ta kaffen ute!  \"}";

        var comment = WeatherCommentPrompt.ParseResponse(json);

        Assert.Equal("Sola titter fram, ta kaffen ute!", comment);
    }

    [Fact]
    public void ParseResponse_MissingComment_Throws()
    {
        var json = "{\"comment\": \"\"}";

        Assert.Throws<InvalidOperationException>(() => WeatherCommentPrompt.ParseResponse(json));
    }

    [Fact]
    public void ParseResponse_EmptyInput_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => WeatherCommentPrompt.ParseResponse(""));
    }
}
