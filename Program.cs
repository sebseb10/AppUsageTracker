using AppUsageTracker.Domain;
using AppUsageTracker.Storage;
using AppUsageTracker.Windows;

var sink = new JsonSegmentSink("usage_log.json");

var now = DateTimeOffset.UtcNow;

while(true)
{
    var app = Windows32.GetActiveAppName();
    var idle = Windows32.GetIdleSeconds();
    Console.WriteLine($"idle={idle}s app={app ?? "null"}");
    Thread.Sleep(1000);
}
