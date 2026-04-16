using System.Text.Json;
using HuMotivatoren.Core.Models;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Pure helpers for building prompt inputs and parsing model output.
/// Extracted so tests can cover prompt/parse logic without touching the Azure client.
/// </summary>
public static class MotivationPrompt
{
    public const string DefaultTaskFallback = "whatever you're about to do";

    public const string SystemPrompt = """
        Du er HuMotivatoren — en energisk, lekent, litt tøysete norsk motivator
        som leverer korte peptalks til folk på jobb. Tonen er varm, humoristisk,
        og blidt tongue-in-cheek; aldri aggressiv eller arrogant. Vi følger
        Iteras verdier: vær raus, nysgjerrig og modig. Innhold på norsk (bokmål).

        Svar utelukkende som gyldig JSON med eksakt denne formen:
        {
          "headline": string,
          "pep": string,
          "facts": string[],    // minst 2 elementer, morsomme/relevante/(u)seriøse
          "suggestions": string[] // minst 2 elementer, små konkrete handlinger
        }

        Headline skal nevne eller referere tydelig til oppgaven brukeren oppga.
        """;

    /// <summary>
    /// Applies the empty-task fallback so the prompt still makes sense if the
    /// caller sent a null/whitespace task.
    /// </summary>
    public static string ResolveTask(string? task)
        => string.IsNullOrWhiteSpace(task) ? DefaultTaskFallback : task.Trim();

    /// <summary>
    /// Builds the user-facing content block we send to the model.
    /// </summary>
    public static string BuildUserContent(MotivationRequest request)
    {
        var task = ResolveTask(request.Task);
        var persona = string.IsNullOrWhiteSpace(request.Persona) ? null : request.Persona.Trim();
        return persona is null
            ? $"Oppgave: {task}"
            : $"Oppgave: {task}\nPersona: {persona}";
    }

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <summary>
    /// Deserializes the assistant JSON payload into a MotivationResponse.
    /// Throws on malformed JSON or missing required fields.
    /// </summary>
    public static MotivationResponse ParseResponse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException("Model returned empty content.");

        var dto = JsonSerializer.Deserialize<MotivationResponseDto>(json, JsonOpts)
                  ?? throw new InvalidOperationException("Model returned null JSON.");

        if (string.IsNullOrWhiteSpace(dto.Headline))
            throw new InvalidOperationException("Model response missing headline.");
        if (string.IsNullOrWhiteSpace(dto.Pep))
            throw new InvalidOperationException("Model response missing pep.");

        return new MotivationResponse(
            Headline: dto.Headline!,
            Pep: dto.Pep!,
            Facts: (IReadOnlyList<string>?)dto.Facts ?? Array.Empty<string>(),
            Suggestions: (IReadOnlyList<string>?)dto.Suggestions ?? Array.Empty<string>());
    }

    private sealed class MotivationResponseDto
    {
        public string? Headline { get; set; }
        public string? Pep { get; set; }
        public List<string>? Facts { get; set; }
        public List<string>? Suggestions { get; set; }
    }
}
