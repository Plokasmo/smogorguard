using System.Runtime.InteropServices;
using System.Security.Principal;
using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public sealed class DependencyCheckerService : IDependencyCheckerService
{
    public DependencyStatus Check()
    {
        var status = new DependencyStatus
        {
            IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows),
            IsAdministrator = IsRunningAsAdministrator()
        };

        status.WireGuardExecutablePath = FindWireGuardExecutable();
        status.WireGuardCliPath = FindWireGuardCliExecutable();
        status.WireGuardInstalled = !string.IsNullOrWhiteSpace(status.WireGuardExecutablePath);
        status.WireGuardCliAvailable = !string.IsNullOrWhiteSpace(status.WireGuardCliPath);
        status.CanWriteLogs = CanWrite(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Smogorguard",
            "logs"));
        status.CanWriteSessions = CanWrite(Path.GetDirectoryName(JsonSessionStoreService.GetDefaultStorePath()) ?? string.Empty);

        if (!status.IsWindows)
        {
            status.Messages.Add("Smogorguard is currently Windows-only.");
        }

        if (!status.WireGuardInstalled)
        {
            status.Messages.Add("WireGuard for Windows was not found. Smogorguard can still open, but VPN actions will be disabled until WireGuard is installed.");
        }

        if (!status.WireGuardCliAvailable)
        {
            status.Messages.Add("WireGuard command-line tool wg.exe was not found. Key generation requires official WireGuard tools.");
        }

        if (!status.CanWriteLogs)
        {
            status.Messages.Add("Smogorguard cannot write to the user log directory.");
        }

        if (!status.CanWriteSessions)
        {
            status.Messages.Add("Smogorguard cannot write to the user sessions directory.");
        }

        return status;
    }

    private static bool IsRunningAsAdministrator()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return false;
        }

        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static string FindWireGuardExecutable()
    {
        var candidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "WireGuard", "wireguard.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "WireGuard", "wireguard.exe")
        };

        return candidates.FirstOrDefault(File.Exists) ?? string.Empty;
    }

    public static string FindWireGuardCliExecutable()
    {
        var candidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "WireGuard", "wg.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "WireGuard", "wg.exe")
        };

        return candidates.FirstOrDefault(File.Exists) ?? string.Empty;
    }

    private static bool CanWrite(string directory)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                return false;
            }

            Directory.CreateDirectory(directory);
            var probePath = Path.Combine(directory, $".write-test-{Guid.NewGuid():N}");
            File.WriteAllText(probePath, string.Empty);
            File.Delete(probePath);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
