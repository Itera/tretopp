using System.Text.Json;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Pure helpers for parsing the weather-comment JSON response. System prompt
/// composition is shared with motivation via <see cref="PersonaPrompt.BuildSystemPrompt"/>;
/// this file only owns the response parser.
/// </summary>
public static class WeatherCommentPrompt
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <summary>
    /// Deserializes the assistant JSON payload into a comment string.
    /// Throws on malformed JSON or missing required fields.
    /// </summary>
    public static string ParseResponse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException("Model returned empty content.");

        var dto = JsonSerializer.Deserialize<WeatherCommentDto>(json, JsonOpts)
                  ?? throw new InvalidOperationException("Model returned null JSON.");

        if (string.IsNullOrWhiteSpace(dto.Comment))
            throw new InvalidOperationException("Model response missing comment.");

        return dto.Comment!.Trim();
    }

    private sealed class WeatherCommentDto
    {
        public string? Comment { get; set; }
    }
}
