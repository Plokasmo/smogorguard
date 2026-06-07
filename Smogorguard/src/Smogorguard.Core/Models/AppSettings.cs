namespace Smogorguard.Core.Models;

public sealed class AppSettings
{
    public string Theme { get; set; } = "Dark";

    public bool AdvancedModeEnabled { get; set; }

    public bool StartMinimized { get; set; }

    public bool EnableVerboseLogging { get; set; }

    public bool RequireConfirmationForEveryExternalAction { get; set; } = true;

    public string LogDirectory { get; set; } = string.Empty;

    public string SessionStorePath { get; set; } = string.Empty;

    public string LastSelectedScreen { get; set; } = "Dashboard";
}
