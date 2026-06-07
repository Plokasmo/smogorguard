namespace Smogorguard.Core.Models;

public sealed class DependencyStatus
{
    public bool IsWindows { get; set; }

    public bool IsAdministrator { get; set; }

    public bool WireGuardInstalled { get; set; }

    public string WireGuardExecutablePath { get; set; } = string.Empty;

    public string WireGuardCliPath { get; set; } = string.Empty;

    public bool WireGuardCliAvailable { get; set; }

    public bool CanWriteLogs { get; set; }

    public bool CanWriteSessions { get; set; }

    public List<string> Messages { get; set; } = [];
}
