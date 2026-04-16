using System.Globalization;
using System.Text;
using HuMotivatoren.Core.Models;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Pure composition of the system prompt: takes the shared system template
/// (from personas/system.md), the persona markdown, and an optional weather
/// snapshot, and returns a single markdown string to send as the system
/// message.
///
/// Kept pure / IO-free so tests can exercise the full composition offline.
/// </summary>
public static class PersonaPrompt
{
    public const string WeatherPlaceholder = "{{weather}}";

    private const string NoWeatherFallback =
        "_Værdata er ikke tilgjengelig akkurat nå — svar uten værhensyn._";

    /// <summary>
    /// Replaces the {{weather}} placeholder in the system template with a
    /// markdown weather block, and appends the persona markdown. If no
    /// persona is supplied, the generic HuMotivatoren template is returned
    /// unchanged (no persona section appended).
    /// </summary>
    public static string BuildSystemPrompt(
        string systemTemplate,
        string? personaMarkdown,
        WeatherSnapshot? weather)
    {
        var weatherBlock = weather is null ? NoWeatherFallback : FormatWeather(weather);

        var sb = new StringBuilder(systemTemplate.Length + 512);
        sb.Append(systemTemplate.Replace(WeatherPlaceholder, weatherBlock));

        if (!string.IsNullOrWhiteSpace(personaMarkdown))
        {
            if (sb.Length > 0 && sb[^1] != '\n') sb.AppendLine();
            sb.AppendLine();
            sb.Append(personaMarkdown);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Compact markdown rendering of the weather snapshot. Keeps the model's
    /// attention on what matters for tone (symbol, temp, rain) without
    /// dumping every field.
    /// </summary>
    public static string FormatWeather(WeatherSnapshot w)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();

        sb.Append("- **Nå:** ").Append(w.Now.SymbolCode)
          .Append(", ").Append(w.Now.AirTemperatureC.ToString("0.#", inv)).Append(" °C")
          .Append(", vind ").Append(w.Now.WindSpeedMs.ToString("0.#", inv)).Append(" m/s");
        if (w.Now.PrecipitationMm is { } rainNow && rainNow > 0)
            sb.Append(", nedbør ").Append(rainNow.ToString("0.#", inv)).Append(" mm");
        sb.AppendLine();

        sb.Append("- **I dag:** ").Append(w.Today.SymbolCode)
          .Append(", ").Append(w.Today.TemperatureMinC.ToString("0.#", inv))
          .Append("–").Append(w.Today.TemperatureMaxC.ToString("0.#", inv)).Append(" °C");
        if (w.Today.TotalPrecipitationMm > 0)
            sb.Append(", nedbør ").Append(w.Today.TotalPrecipitationMm.ToString("0.#", inv)).Append(" mm");
        sb.AppendLine();

        sb.Append("- **I morgen:** ").Append(w.Tomorrow.SymbolCode)
          .Append(", ").Append(w.Tomorrow.TemperatureMinC.ToString("0.#", inv))
          .Append("–").Append(w.Tomorrow.TemperatureMaxC.ToString("0.#", inv)).Append(" °C");
        if (w.Tomorrow.TotalPrecipitationMm > 0)
            sb.Append(", nedbør ").Append(w.Tomorrow.TotalPrecipitationMm.ToString("0.#", inv)).Append(" mm");

        return sb.ToString();
    }
}
