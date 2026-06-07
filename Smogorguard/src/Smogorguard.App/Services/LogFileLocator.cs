using System.IO;

namespace Smogorguard.App.Services;

public static class LogFileLocator
{
    public static string GetLogFilePath()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, "Smogorguard", "logs", "smogorguard.log");
    }
}
