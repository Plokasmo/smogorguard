namespace Smogorguard.Core.Models;

public sealed class ClientSettings
{
    public string ServerAddressOrHostName { get; set; } = string.Empty;

    public int ServerPort { get; set; } = 51820;

    public string AllowedIPs { get; set; } = "10.8.0.0/24";

    public string Dns { get; set; } = string.Empty;

    public int? Mtu { get; set; }

    public int? PersistentKeepalive { get; set; } = 25;

    public bool FullTunnelEnabled { get; set; }
}
