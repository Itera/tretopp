using HuMotivatoren.Core.Options;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Reads the shared system templates and per-persona markdown files from disk.
/// Frontend persona ids map to filenames here — if the ids change, update the
/// map rather than renaming files (so the frontend contract stays stable).
/// </summary>
public sealed class PersonaFileLoader
{
    public const string MotivationSystemFileName = "system-motivation.md";
    public const string WeatherSystemFileName = "system-weather.md";

    private static readonly IReadOnlyDictionary<string, string> IdToFilename =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["chuck-norris"]    = "chuck_norris.md",
            ["developer"]       = "dev.md",
            ["norwegian-king"]  = "king.md",
        };

    private readonly PersonaOptions _options;

    public PersonaFileLoader(PersonaOptions options)
    {
        _options = options;
    }

    /// <summary>
    /// Shared template for the full motivation flow (headline/pep/facts/suggestions).
    /// </summary>
    public string LoadMotivationSystemTemplate()
        => ReadFile(MotivationSystemFileName);

    /// <summary>
    /// Shared template for the short persona-voiced weather comment.
    /// </summary>
    public string LoadWeatherSystemTemplate()
        => ReadFile(WeatherSystemFileName);

    /// <summary>
    /// Returns the persona markdown, or null if the id is unknown or the file
    /// is missing / empty. Callers use that signal to fall back to a
    /// persona-less prompt.
    /// </summary>
    public string? TryLoadPersona(string? personaId)
    {
        if (string.IsNullOrWhiteSpace(personaId)) return null;
        if (!IdToFilename.TryGetValue(personaId.Trim(), out var filename)) return null;

        var content = ReadFile(filename);
        return string.IsNullOrWhiteSpace(content) ? null : content;
    }

    private string ReadFile(string filename)
    {
        var path = Path.Combine(_options.PersonasPath, filename);
        return File.Exists(path) ? File.ReadAllText(path) : "";
    }
}
