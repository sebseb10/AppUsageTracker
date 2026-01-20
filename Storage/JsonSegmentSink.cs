using System.Text.Json;
using AppUsageTracker.Domain;

namespace AppUsageTracker.Storage;

public sealed class JsonSegmentSink
{
    private readonly string _path;
    private static JsonSerializerOptions _jsonOptions = new(){ WriteIndented = false };

    public JsonSegmentSink(string path)
    {
        _path = path;
    }

    public void Append(UsageSegment segment)
    {
        var payload = new
        {
            start = segment.Start.ToUniversalTime().ToString("O"),
            end = segment.End.ToUniversalTime().ToString("O"),
            seconds = segment.Seconds,
            app = segment.App
        };

        var line = JsonSerializer.Serialize(payload, _jsonOptions);
        File.AppendAllText(_path, line + Environment.NewLine);
    }

}