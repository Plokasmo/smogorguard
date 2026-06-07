using System.Text;
using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public sealed class ConfigGeneratorService : IConfigGeneratorService
{
    public OperationResult<string> Generate(WireGuardConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.PrivateKey))
        {
            return OperationResult<string>.Failure("Private key is required.");
        }

        var builder = new StringBuilder();
        builder.AppendLine("[Interface]");
        builder.AppendLine($"PrivateKey = {config.PrivateKey}");

        AppendOptional(builder, "Address", config.Address);
        AppendOptional(builder, "DNS", config.Dns);

        if (config.ListenPort is not null)
        {
            builder.AppendLine($"ListenPort = {config.ListenPort}");
        }

        if (config.Mtu is not null)
        {
            builder.AppendLine($"MTU = {config.Mtu}");
        }

        foreach (var peer in config.Peers)
        {
            if (string.IsNullOrWhiteSpace(peer.PublicKey))
            {
                return OperationResult<string>.Failure("Every peer must include a public key.");
            }

            builder.AppendLine();
            builder.AppendLine("[Peer]");
            builder.AppendLine($"PublicKey = {peer.PublicKey}");
            AppendOptional(builder, "PresharedKey", peer.PresharedKey);
            AppendOptional(builder, "AllowedIPs", peer.AllowedIPs);
            AppendOptional(builder, "Endpoint", peer.Endpoint);

            if (peer.PersistentKeepalive is not null)
            {
                builder.AppendLine($"PersistentKeepalive = {peer.PersistentKeepalive}");
            }
        }

        return OperationResult<string>.Success(builder.ToString().TrimEnd());
    }

    public OperationResult<string> GenerateFromSession(VpnSession session)
    {
        var config = session.Type switch
        {
            VpnSessionType.Client => CreateClientConfig(session),
            VpnSessionType.Server => CreateServerConfig(session),
            _ => null
        };

        return config is null
            ? OperationResult<string>.Failure("Unsupported session type.")
            : Generate(config);
    }

    private static WireGuardConfig CreateClientConfig(VpnSession session)
    {
        return new WireGuardConfig
        {
            PrivateKey = session.PrivateKey,
            Address = session.VpnAddress,
            Dns = session.Dns,
            Mtu = session.Mtu,
            Peers =
            [
                new PeerConfig
                {
                    PublicKey = session.ServerPublicKey,
                    AllowedIPs = session.FullTunnelEnabled ? "0.0.0.0/0, ::/0" : session.AllowedIPs,
                    Endpoint = string.IsNullOrWhiteSpace(session.ServerAddress)
                        ? string.Empty
                        : $"{session.ServerAddress}:{session.ServerPort}",
                    PersistentKeepalive = session.PersistentKeepalive
                }
            ]
        };
    }

    private static WireGuardConfig CreateServerConfig(VpnSession session)
    {
        return new WireGuardConfig
        {
            PrivateKey = session.PrivateKey,
            Address = session.VpnAddress,
            ListenPort = session.ServerPort,
            Mtu = session.Mtu
        };
    }

    private static void AppendOptional(StringBuilder builder, string key, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            builder.AppendLine($"{key} = {value}");
        }
    }
}
