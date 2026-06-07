using Smogorguard.Core.Models;
using Smogorguard.Core.Services;
using Xunit;

namespace Smogorguard.Tests;

public sealed class ConfigGeneratorTests
{
    [Fact]
    public void GenerateFromClientSessionUsesFullTunnelAllowedIpsWhenEnabled()
    {
        var session = new VpnSession
        {
            Name = "Client",
            Type = VpnSessionType.Client,
            PrivateKey = "client-private",
            ServerPublicKey = "server-public",
            ServerAddress = "vpn.example.com",
            ServerPort = 51820,
            VpnAddress = "10.8.0.2/32",
            AllowedIPs = "10.8.0.0/24",
            FullTunnelEnabled = true,
            PersistentKeepalive = 25
        };

        var result = new ConfigGeneratorService().GenerateFromSession(session);

        Assert.True(result.IsSuccess);
        Assert.Contains("AllowedIPs = 0.0.0.0/0, ::/0", result.Value);
        Assert.Contains("Endpoint = vpn.example.com:51820", result.Value);
    }

    [Fact]
    public void GenerateFailsWhenPrivateKeyIsMissing()
    {
        var result = new ConfigGeneratorService().Generate(new WireGuardConfig());

        Assert.True(result.IsFailure);
        Assert.Equal("Private key is required.", result.Message);
    }
}
