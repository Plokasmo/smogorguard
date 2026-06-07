using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public static class PermissionCatalog
{
    public static IReadOnlyList<PermissionRequirement> RequiredConfirmations { get; } =
    [
        new(PermissionCategory.DependencyInstall, "Installing WireGuard", "Smogorguard must ask before downloading, launching, or installing WireGuard."),
        new(PermissionCategory.AdminElevation, "Administrator elevation", "Smogorguard must explain why elevation is needed before requesting it."),
        new(PermissionCategory.WireGuardTunnel, "WireGuard tunnel changes", "Creating, starting, stopping, or removing tunnels changes system VPN state."),
        new(PermissionCategory.Firewall, "Firewall changes", "Firewall rules affect what network traffic is allowed."),
        new(PermissionCategory.Routing, "Routing changes", "Route changes can affect internet and LAN access."),
        new(PermissionCategory.FullTunnel, "Full tunnel mode", "Full tunnel mode can send internet traffic through the VPN server."),
        new(PermissionCategory.KillSwitch, "Kill switch", "Kill switch rules can block non-VPN traffic and must be reversible."),
        new(PermissionCategory.Upnp, "UPnP port forwarding", "UPnP asks the router to expose a port to the internet."),
        new(PermissionCategory.StartupBehavior, "Startup behavior", "Automatic startup changes how the app behaves after login.")
    ];
}
