namespace AppUsageTracker.Domain;

public sealed record UsageSegment(DateTimeOffset Start, DateTimeOffset End, string App)
{
    public long Seconds => Math.Max(0, (long)(End - Start).TotalSeconds);
}