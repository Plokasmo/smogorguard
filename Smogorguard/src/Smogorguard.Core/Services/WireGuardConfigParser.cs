using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public sealed class WireGuardConfigParser : IWireGuardConfigParser
{
    public OperationResult<WireGuardConfig> Parse(string configText)
    {
        if (string.IsNullOrWhiteSpace(configText))
        {
            return OperationResult<WireGuardConfig>.Failure("Config text is empty.");
        }

        var config = new WireGuardConfig();
        PeerConfig? currentPeer = null;
        var section = string.Empty;

        foreach (var rawLine in configText.Split(["\r\n", "\n"], StringSplitOptions.None))
        {
            var line = StripComment(rawLine).Trim();

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
            {
                section = line[1..^1].Trim();

                if (section.Equals("Peer", StringComparison.OrdinalIgnoreCase))
                {
                    currentPeer = new PeerConfig();
                    config.Peers.Add(currentPeer);
                }

                continue;
            }

            var separatorIndex = line.IndexOf('=');

            if (separatorIndex < 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim();

            if (section.Equals("Interface", StringComparison.OrdinalIgnoreCase))
            {
                ApplyInterfaceValue(config, key, value);
            }
            else if (section.Equals("Peer", StringComparison.OrdinalIgnoreCase) && currentPeer is not null)
            {
                ApplyPeerValue(currentPeer, key, value);
            }
        }

        return string.IsNullOrWhiteSpace(config.PrivateKey)
            ? OperationResult<WireGuardConfig>.Failure("Config is missing an interface private key.")
            : OperationResult<WireGuardConfig>.Success(config);
    }

    public OperationResult<VpnSession> ParseClientSession(string configText, string sessionName)
    {
        var parseResult = Parse(configText);

        if (parseResult.IsFailure || parseResult.Value is null)
        {
            return OperationResult<VpnSession>.Failure(parseResult.Message ?? "Could not parse WireGuard config.", parseResult.Exception);
        }

        var config = parseResult.Value;
        var peer = config.Peers.FirstOrDefault();

        if (peer is null)
        {
            return OperationResult<VpnSession>.Failure("Client config must include a peer.");
        }

        var endpointParts = SplitEndpoint(peer.Endpoint);
        var session = new VpnSession
        {
            Name = string.IsNullOrWhiteSpace(sessionName) ? "Imported session" : sessionName,
            Type = VpnSessionType.Client,
            PrivateKey = config.PrivateKey,
            VpnAddress = config.Address,
            Dns = config.Dns,
            Mtu = config.Mtu,
            ServerPublicKey = peer.PublicKey,
            ServerAddress = endpointParts.address,
            ServerPort = endpointParts.port ?? 51820,
            AllowedIPs = peer.AllowedIPs,
            PersistentKeepalive = peer.PersistentKeepalive,
            FullTunnelEnabled = peer.AllowedIPs.Contains("0.0.0.0/0", StringComparison.Ordinal)
                || peer.AllowedIPs.Contains("::/0", StringComparison.Ordinal)
        };
        session.Status = session.IsValid() ? VpnSessionStatus.Ready : VpnSessionStatus.MissingRequiredData;

        return OperationResult<VpnSession>.Success(session);
    }

    private static void ApplyInterfaceValue(WireGuardConfig config, string key, string value)
    {
        if (key.Equals("PrivateKey", StringComparison.OrdinalIgnoreCase))
        {
            config.PrivateKey = value;
        }
        else if (key.Equals("Address", StringComparison.OrdinalIgnoreCase))
        {
            config.Address = value;
        }
        else if (key.Equals("DNS", StringComparison.OrdinalIgnoreCase))
        {
            config.Dns = value;
        }
        else if (key.Equals("ListenPort", StringComparison.OrdinalIgnoreCase) && int.TryParse(value, out var listenPort))
        {
            config.ListenPort = listenPort;
        }
        else if (key.Equals("MTU", StringComparison.OrdinalIgnoreCase) && int.TryParse(value, out var mtu))
        {
            config.Mtu = mtu;
        }
    }

    private static void ApplyPeerValue(PeerConfig peer, string key, string value)
    {
        if (key.Equals("PublicKey", StringComparison.OrdinalIgnoreCase))
        {
            peer.PublicKey = value;
        }
        else if (key.Equals("PresharedKey", StringComparison.OrdinalIgnoreCase))
        {
            peer.PresharedKey = value;
        }
        else if (key.Equals("AllowedIPs", StringComparison.OrdinalIgnoreCase))
        {
            peer.AllowedIPs = value;
        }
        else if (key.Equals("Endpoint", StringComparison.OrdinalIgnoreCase))
        {
            peer.Endpoint = value;
        }
        else if (key.Equals("PersistentKeepalive", StringComparison.OrdinalIgnoreCase) && int.TryParse(value, out var keepalive))
        {
            peer.PersistentKeepalive = keepalive;
        }
    }

    private static string StripComment(string line)
    {
        var hashIndex = line.IndexOf('#');
        var semicolonIndex = line.IndexOf(';');

        var commentIndex = (hashIndex, semicolonIndex) switch
        {
            (>= 0, >= 0) => Math.Min(hashIndex, semicolonIndex),
            (>= 0, _) => hashIndex,
            (_, >= 0) => semicolonIndex,
            _ => -1
        };

        return commentIndex >= 0 ? line[..commentIndex] : line;
    }

    private static (string address, int? port) SplitEndpoint(string endpoint)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return (string.Empty, null);
        }

        var trimmed = endpoint.Trim();

        if (trimmed.StartsWith("[", StringComparison.Ordinal))
        {
            var endBracket = trimmed.IndexOf(']');
            var address = endBracket > 0 ? trimmed[1..endBracket] : trimmed;
            var port = endBracket > 0 && trimmed.Length > endBracket + 2 && int.TryParse(trimmed[(endBracket + 2)..], out var parsedPort)
                ? parsedPort
                : (int?)null;
            return (address, port);
        }

        var lastColon = trimmed.LastIndexOf(':');

        if (lastColon > 0 && int.TryParse(trimmed[(lastColon + 1)..], out var portValue))
        {
            return (trimmed[..lastColon], portValue);
        }

        return (trimmed, null);
    }
}
