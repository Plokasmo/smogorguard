using Smogorguard.Core.Services;
using Xunit;

namespace Smogorguard.Tests;

public sealed class WireGuardConfigParserTests
{
    [Fact]
    public void ParseClientSessionMapsPeerEndpointAndFullTunnel()
    {
        const string config = """
            [Interface]
            PrivateKey = client-private
            Address = 10.8.0.2/32
            DNS = 1.1.1.1
            MTU = 1420

            [Peer]
            PublicKey = server-public
            AllowedIPs = 0.0.0.0/0, ::/0
            Endpoint = vpn.example.com:51820
            PersistentKeepalive = 25
            """;

        var result = new WireGuardConfigParser().ParseClientSession(config, "Imported");

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Imported", result.Value.Name);
        Assert.Equal("vpn.example.com", result.Value.ServerAddress);
        Assert.Equal(51820, result.Value.ServerPort);
        Assert.Equal("server-public", result.Value.ServerPublicKey);
        Assert.True(result.Value.FullTunnelEnabled);
    }

    [Fact]
    public void ParseFailsWhenInterfacePrivateKeyIsMissing()
    {
        const string config = """
            [Interface]
            Address = 10.8.0.2/32
            """;

        var result = new WireGuardConfigParser().Parse(config);

        Assert.True(result.IsFailure);
    }
}
