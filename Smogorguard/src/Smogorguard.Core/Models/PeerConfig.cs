namespace Smogorguard.Core.Models;

public sealed class PeerConfig
{
    public string Name { get; set; } = string.Empty;

    public string PublicKey { get; set; } = string.Empty;

    public string PresharedKey { get; set; } = string.Empty;

    public string AllowedIPs { get; set; } = string.Empty;

    public string Endpoint { get; set; } = string.Empty;

    public int? PersistentKeepalive { get; set; }
}
