namespace HuMotivatoren.Core.Status;

public enum StatusLevel
{
    Ok,
    Degraded,
    Down,
    NotConfigured,
}

public sealed record StatusCheckResult(string Name, StatusLevel Status, string Detail);

public interface IStatusCheck
{
    string Name { get; }
    Task<StatusCheckResult> CheckAsync(CancellationToken ct);
}
