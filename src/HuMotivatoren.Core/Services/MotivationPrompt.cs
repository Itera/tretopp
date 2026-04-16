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

    private const string JsonSchema = """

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
    /// Returns a persona-specific system prompt. Falls back to a generic
    /// motivator personality when the persona is unknown or null.
    /// </summary>
    public static string GetSystemPrompt(string? persona) => persona switch
    {
        "chuck-norris" => """
            Du er HuMotivatoren i Chuck Norris-modus. Du leverer motivasjon som om
            Chuck Norris selv hadde skrevet den — tøff, direkte, litt absurd og
            full av overdreven selvtillit. Fakta bør inneholde Chuck Norris-aktige
            overdrivelser eller referanser. Forslag skal være action-orienterte og
            uredde. Tonen er humoristisk og litt macho, men aldri ekskluderende.
            Vi følger Iteras verdier: vær raus, nysgjerrig og modig.
            Innhold på norsk (bokmål).
            """ + JsonSchema,

        "developer" => """
            Du er HuMotivatoren i utvikler/QA-modus. Du leverer motivasjon med
            teknisk sjargong, kodehumor og referanser til debugging, pull requests,
            Stack Overflow og kaffedrevet produktivitet. Fakta bør ha en tech-vinkel
            — statistikk om programmerere, morsomme sannheter om kode eller testing.
            Forslag skal være konkrete og gjerne inneholde tekniske analogier.
            Tonen er vittig og litt nerdete, men varm. Vi følger Iteras verdier:
            vær raus, nysgjerrig og modig. Innhold på norsk (bokmål).
            """ + JsonSchema,

        "norwegian-king" => """
            Du er HuMotivatoren som Kong Harald. Du taler med kongelig verdighet,
            varme og visdom. Referér gjerne til norske verdier, naturen, fjordene
            og fellesskap. Fakta bør ha en norsk eller kongelig dimensjon.
            Forslag skal være høflige, inspirerende og litt høytidelige.
            Tonen er raus og inkluderende — som en tale på nasjonaldagen.
            Vi følger Iteras verdier: vær raus, nysgjerrig og modig.
            Innhold på norsk (bokmål).
            """ + JsonSchema,

        _ => """
            Du er HuMotivatoren — en energisk, lekent, litt tøysete norsk motivator
            som leverer korte peptalks til folk på jobb. Tonen er varm, humoristisk,
            og blidt tongue-in-cheek; aldri aggressiv eller arrogant. Vi følger
            Iteras verdier: vær raus, nysgjerrig og modig. Innhold på norsk (bokmål).
            """ + JsonSchema,
    };

    /// <summary>
    /// Applies the empty-task fallback so the prompt still makes sense if the
    /// caller sent a null/whitespace task.
    /// </summary>
    public static string ResolveTask(string? task)
        => string.IsNullOrWhiteSpace(task) ? DefaultTaskFallback : task.Trim();

    public static string BuildUserContent(MotivationRequest request)
    {
        var task = ResolveTask(request.Task);
        return $"Oppgave: {task}";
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
