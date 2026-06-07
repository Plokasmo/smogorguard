namespace Smogorguard.Core.Models;

public sealed class LogEntry
{
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;

    public string Level { get; set; } = "Information";

    public string Message { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;
}
