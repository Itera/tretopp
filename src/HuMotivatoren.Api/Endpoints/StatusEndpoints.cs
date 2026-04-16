using System.Diagnostics;
using System.Reflection;
using HuMotivatoren.Api.Status;
using HuMotivatoren.Core.Status;

namespace HuMotivatoren.Api.Endpoints;

public static class StatusEndpoints
{
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(2);

    public static RouteGroupBuilder MapStatusEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/status");

        group.MapGet("/", async (
            IEnumerable<IStatusCheck> checks,
            StartupInfo startup,
            IWebHostEnvironment env,
            CancellationToken ct) =>
        {
            var now = DateTimeOffset.UtcNow;

            var results = await Task.WhenAll(checks.Select(c => RunWithTimeoutAsync(c, ct)));

            var overall = StatusAggregator.Derive(results);

            var response = new
            {
                overall = OverallToString(overall),
                version = GetVersion(),
                environment = env.EnvironmentName,
                startedAt = startup.StartedAt.UtcDateTime,
                uptimeSeconds = (now - startup.StartedAt).TotalSeconds,
                checks = results.Select(r => new
                {
                    name = r.Name,
                    status = StatusToString(r.Status),
                    detail = r.Detail,
                }),
            };

            return Results.Ok(response);
        });

        return group;
    }

    private static async Task<StatusCheckResult> RunWithTimeoutAsync(IStatusCheck check, CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(CheckTimeout);

        try
        {
            return await check.CheckAsync(cts.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return new StatusCheckResult(check.Name, StatusLevel.Degraded, "timed out");
        }
        catch (Exception ex)
        {
            return new StatusCheckResult(check.Name, StatusLevel.Down, $"check threw: {ex.Message}");
        }
    }

    private static string GetVersion()
    {
        var asm = typeof(StatusEndpoints).Assembly;
        var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(info))
        {
            // Strip trailing "+<git-sha>" build metadata for cleaner display.
            var plus = info.IndexOf('+');
            return plus >= 0 ? info[..plus] : info;
        }
        return asm.GetName().Version?.ToString() ?? "0.0.0";
    }

    private static string StatusToString(StatusLevel level) => level switch
    {
        StatusLevel.Ok => "ok",
        StatusLevel.Degraded => "degraded",
        StatusLevel.Down => "down",
        StatusLevel.NotConfigured => "not_configured",
        _ => "unknown",
    };

    private static string OverallToString(OverallStatus overall) => overall switch
    {
        OverallStatus.Ok => "ok",
        OverallStatus.Degraded => "degraded",
        OverallStatus.Down => "down",
        _ => "unknown",
    };
}
