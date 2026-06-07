using System.IO;
using Smogorguard.Core.Models;
using Smogorguard.Core.Services;

namespace Smogorguard.App.Services;

public sealed class DebugResetService
{
    public OperationResult ResetUserData()
    {
        try
        {
            DeleteIfExists(Path.GetDirectoryName(JsonSessionStoreService.GetDefaultStorePath()));
            DeleteIfExists(Path.GetDirectoryName(JsonAppSettingsStoreService.GetDefaultSettingsPath()));
            return OperationResult.Success("Deleted Smogorguard user settings and saved sessions. Restart the app to recreate defaults.");
        }
        catch (Exception exception)
        {
            return OperationResult.Failure("Could not complete full restart cleanup.", exception);
        }
    }

    private static void DeleteIfExists(string? directory)
    {
        if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
