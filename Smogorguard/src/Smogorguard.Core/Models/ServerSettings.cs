namespace Smogorguard.Core.Models;

public sealed class ServerSettings
{
    public string PublicAddressOrHostName { get; set; } = string.Empty;

    public int ListenPort { get; set; } = 51820;

    public string VpnSubnet { get; set; } = "10.8.0.0/24";

    public int MaximumClients { get; set; } = 5;
}
