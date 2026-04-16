using HuMotivatoren.Core.Services;
using HuMotivatoren.Core.Status;

namespace HuMotivatoren.Api.Status;

public sealed class MotivationServiceCheck : IStatusCheck
{
    private readonly IServiceScopeFactory _scopeFactory;

    public MotivationServiceCheck(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public string Name => "motivation";

    public Task<StatusCheckResult> CheckAsync(CancellationToken ct)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IMotivationService>();
            var ok = service is not null;
            return Task.FromResult(ok
                ? new StatusCheckResult(Name, StatusLevel.Ok, $"IMotivationService resolvable ({service!.GetType().Name})")
                : new StatusCheckResult(Name, StatusLevel.Down, "IMotivationService not resolvable"));
        }
        catch (Exception ex)
        {
            return Task.FromResult(new StatusCheckResult(Name, StatusLevel.Down, $"Resolve failed: {ex.Message}"));
        }
    }
}

// Extension point: to add external-API checks (e.g. met.no weather), create a new
// IStatusCheck implementation here and register it in Program.cs. Keep timeouts short —
// the endpoint applies a per-check timeout and marks timeouts as Degraded.
