namespace Smogorguard.Core.Models;

public sealed class WireGuardConfig
{
    public string PrivateKey { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Dns { get; set; } = string.Empty;

    public int? ListenPort { get; set; }

    public int? Mtu { get; set; }

    public List<PeerConfig> Peers { get; set; } = [];
}
