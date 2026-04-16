namespace HuMotivatoren.Core.Status;

public enum OverallStatus
{
    Ok,
    Degraded,
    Down,
}

public static class StatusAggregator
{
    // NotConfigured is informational — does not degrade the overall status.
    public static OverallStatus Derive(IEnumerable<StatusCheckResult> checks)
    {
        var hasDown = false;
        var hasDegraded = false;

        foreach (var c in checks)
        {
            switch (c.Status)
            {
                case StatusLevel.Down:
                    hasDown = true;
                    break;
                case StatusLevel.Degraded:
                    hasDegraded = true;
                    break;
            }
        }

        if (hasDown) return OverallStatus.Down;
        if (hasDegraded) return OverallStatus.Degraded;
        return OverallStatus.Ok;
    }
}
