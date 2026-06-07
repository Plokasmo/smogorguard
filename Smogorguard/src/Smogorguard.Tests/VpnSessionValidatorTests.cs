using Smogorguard.Core.Models;
using Smogorguard.Core.Services;
using Xunit;

namespace Smogorguard.Tests;

public sealed class VpnSessionValidatorTests
{
    [Fact]
    public void ValidateClientSessionReportsMissingRequiredFields()
    {
        var session = new VpnSession
        {
            Name = "Client",
            Type = VpnSessionType.Client
        };

        var result = new VpnSessionValidator().Validate(session);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, message => message.Contains("server address", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(result.Errors, message => message.Contains("server public key", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(result.Errors, message => message.Contains("private key", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ValidateClientSessionWarnsForFullTunnelPreference()
    {
        var session = new VpnSession
        {
            Name = "Client",
            Type = VpnSessionType.Client,
            ServerAddress = "vpn.example.com",
            ServerPort = 51820,
            ServerPublicKey = "server-public",
            PrivateKey = "client-private",
            VpnAddress = "10.8.0.2/32",
            AllowedIPs = "10.8.0.0/24",
            FullTunnelEnabled = true
        };

        var result = new VpnSessionValidator().Validate(session);

        Assert.True(result.IsValid);
        Assert.Contains(result.Warnings, message => message.Contains("Full tunnel", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ValidateClientSessionRejectsInvalidAllowedIpText()
    {
        var session = CreateValidClientSession();
        session.AllowedIPs = "not an ip range";

        var result = new VpnSessionValidator().Validate(session);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, message => message.Contains("Allowed IPs", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ValidateClientSessionRejectsInvalidServerAddressText()
    {
        var session = CreateValidClientSession();
        session.ServerAddress = "bad host name!";

        var result = new VpnSessionValidator().Validate(session);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, message => message.Contains("Server address", StringComparison.OrdinalIgnoreCase));
    }

    private static VpnSession CreateValidClientSession()
    {
        return new VpnSession
        {
            Name = "Client",
            Type = VpnSessionType.Client,
            ServerAddress = "vpn.example.com",
            ServerPort = 51820,
            ServerPublicKey = "server-public",
            PrivateKey = "client-private",
            VpnAddress = "10.8.0.2/32",
            AllowedIPs = "10.8.0.0/24"
        };
    }
}
