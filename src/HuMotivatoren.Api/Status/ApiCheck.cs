using HuMotivatoren.Core.Status;

namespace HuMotivatoren.Api.Status;

public sealed class ApiCheck : IStatusCheck
{
    public string Name => "api";

    public Task<StatusCheckResult> CheckAsync(CancellationToken ct)
        => Task.FromResult(new StatusCheckResult(Name, StatusLevel.Ok, "HuMotivatoren.Api running"));
}
