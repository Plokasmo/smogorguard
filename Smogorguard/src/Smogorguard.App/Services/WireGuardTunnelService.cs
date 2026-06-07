using System.IO;
using Smogorguard.Core.Models;
using Smogorguard.Core.Services;

namespace Smogorguard.App.Services;

public sealed class WireGuardTunnelService
{
    private readonly ElevatedProcessService _elevatedProcessService;

    public WireGuardTunnelService()
        : this(new ElevatedProcessService())
    {
    }

    public WireGuardTunnelService(ElevatedProcessService elevatedProcessService)
    {
        _elevatedProcessService = elevatedProcessService;
    }

    public OperationResult InstallTunnel(string configPath)
    {
        if (string.IsNullOrWhiteSpace(configPath) || !File.Exists(configPath))
        {
            return OperationResult.Failure("Config file must be saved before installing a tunnel.");
        }

        var wireGuardPath = new DependencyCheckerService().Check().WireGuardExecutablePath;

        if (string.IsNullOrWhiteSpace(wireGuardPath) || !File.Exists(wireGuardPath))
        {
            return OperationResult.Failure("WireGuard for Windows was not found. Install WireGuard before installing a tunnel.");
        }

        return _elevatedProcessService.RunElevated(wireGuardPath, $"/installtunnelservice \"{configPath}\"");
    }

    public OperationResult RemoveTunnel(string tunnelName)
    {
        if (string.IsNullOrWhiteSpace(tunnelName))
        {
            return OperationResult.Failure("Tunnel name is required.");
        }

        var wireGuardPath = new DependencyCheckerService().Check().WireGuardExecutablePath;

        if (string.IsNullOrWhiteSpace(wireGuardPath) || !File.Exists(wireGuardPath))
        {
            return OperationResult.Failure("WireGuard for Windows was not found.");
        }

        return _elevatedProcessService.RunElevated(wireGuardPath, $"/uninstalltunnelservice \"{tunnelName}\"");
    }

    public static string GetTunnelNameFromConfigPath(string configPath)
    {
        return Path.GetFileNameWithoutExtension(configPath);
    }
}
