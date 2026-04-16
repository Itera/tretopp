using HuMotivatoren.Core.Status;

namespace HuMotivatoren.Api.Status;

// Placeholder: no DbContext is wired yet. When a database is introduced,
// replace the body with an actual connectivity probe (e.g. DbContext.Database.CanConnectAsync).
public sealed class DatabaseCheck : IStatusCheck
{
    public string Name => "database";

    public Task<StatusCheckResult> CheckAsync(CancellationToken ct)
        => Task.FromResult(new StatusCheckResult(Name, StatusLevel.NotConfigured, "No database configured"));
}
