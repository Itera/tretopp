namespace HuMotivatoren.Core.Options;

/// <summary>
/// Where to find persona markdown files. Defaults to a "personas" folder
/// alongside the executable (populated via Content include in the API csproj).
/// Override with the PERSONAS_PATH env var if needed.
/// </summary>
public sealed class PersonaOptions
{
    public string PersonasPath { get; set; } = "";
}
