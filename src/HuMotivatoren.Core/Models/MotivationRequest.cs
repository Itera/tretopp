namespace HuMotivatoren.Core.Models;

public record MotivationRequest(string Task, string? Persona = null);

public record MotivationResponse(
    string Headline,
    string Pep,
    IReadOnlyList<string> Facts,
    IReadOnlyList<string> Suggestions);
