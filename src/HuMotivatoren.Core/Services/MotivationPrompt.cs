using System.Text.Json;
using HuMotivatoren.Core.Models;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Pure helpers for building the user-facing prompt input and parsing the
/// model's JSON output. System prompt composition lives in
/// <see cref="PersonaPrompt"/>; this file only owns the user message and the
/// response parser.
/// </summary>
public static class MotivationPrompt
{
    public const string DefaultTaskFallback = "whatever you're about to do";

    /// <summary>
    /// Applies the empty-task fallback so the prompt still makes sense if the
    /// caller sent a null/whitespace task.
    /// </summary>
    public static string ResolveTask(string? task)
        => string.IsNullOrWhiteSpace(task) ? DefaultTaskFallback : task.Trim();

    /// <summary>
    /// Builds the user message. Persona context lives in the system prompt
    /// (see <see cref="PersonaPrompt"/>), so the user message only carries
    /// the task.
    /// </summary>
    public static string BuildUserContent(MotivationRequest request)
        => $"Oppgave: {ResolveTask(request.Task)}";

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
