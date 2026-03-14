using AppUsageTracker.Domain;
using AppUsageTracker.Storage;
using AppUsageTracker.Windows;

var sink = new JsonSegmentSink("usage_log.json");

string? currentApp = null;
DateTimeOffset? segmentStart = null;

while(true)
{
    var activeApp = Windows32.GetActiveAppName();
    var idle = Windows32.GetIdleSeconds();
    var now = DateTimeOffset.UtcNow;

    if (currentApp == null && activeApp != null && idle < 60)
    {
        currentApp = activeApp;
        segmentStart = now;
        Console.WriteLine($"Started tracking {currentApp}");
    }

    Console.WriteLine(Windows32.GetActiveAppName() ?? "null");
    Thread.Sleep(1000);
}
