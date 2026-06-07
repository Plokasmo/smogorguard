using Smogorguard.Core.Models;
using System.Net;
using System.Text.RegularExpressions;

namespace Smogorguard.Core.Services;

public sealed class VpnSessionValidator : IVpnSessionValidator
{
    public SessionValidationResult Validate(VpnSession session)
    {
        var result = new SessionValidationResult();

        if (string.IsNullOrWhiteSpace(session.Name))
        {
            result.Errors.Add("Session name is required.");
        }

        if (session.ServerPort is < 1 or > 65535)
        {
            result.Errors.Add("Server port must be between 1 and 65535.");
        }

        if (!string.IsNullOrWhiteSpace(session.ServerAddress) && !LooksLikeHostNameOrIp(session.ServerAddress))
        {
            result.Errors.Add("Server address must be an IPv4 address, IPv6 address, domain, or DDNS hostname.");
        }

        if (session.Type == VpnSessionType.Client)
        {
            ValidateClientSession(session, result);
        }
        else
        {
            ValidateServerSession(session, result);
        }

        if (session.FullTunnelEnabled)
        {
            result.Warnings.Add("Full tunnel changes client routing in real use. Smogorguard will require explicit confirmation before implementing any routing changes.");
        }

        if (session.KillSwitchEnabled)
        {
            result.Warnings.Add("Kill switch is only saved as a preference right now. Real kill-switch behavior must include warnings and emergency restore.");
        }

        if (session.AutoStartEnabled)
        {
            result.Warnings.Add("Auto-start is only saved as a preference right now. No startup task or service is created yet.");
        }

        return result;
    }

    private static void ValidateClientSession(VpnSession session, SessionValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(session.ServerAddress))
        {
            result.Errors.Add("Client sessions need a server address, domain, or DDNS hostname.");
        }

        if (string.IsNullOrWhiteSpace(session.ServerPublicKey))
        {
            result.Errors.Add("Client sessions need the server public key.");
        }

        if (string.IsNullOrWhiteSpace(session.PrivateKey))
        {
            result.Errors.Add("Client sessions need a private key.");
        }

        if (string.IsNullOrWhiteSpace(session.VpnAddress))
        {
            result.Errors.Add("Client sessions need a VPN address, for example 10.8.0.2/32.");
        }
        else if (!LooksLikeCidrList(session.VpnAddress))
        {
            result.Errors.Add("VPN address must use CIDR format, for example 10.8.0.2/32.");
        }

        if (string.IsNullOrWhiteSpace(session.AllowedIPs))
        {
            result.Errors.Add("Client sessions need allowed IPs.");
        }
        else if (!LooksLikeCidrList(session.AllowedIPs))
        {
            result.Errors.Add("Allowed IPs must be comma-separated CIDR ranges, for example 10.8.0.0/24 or 0.0.0.0/0, ::/0.");
        }
    }

    private static void ValidateServerSession(VpnSession session, SessionValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(session.PrivateKey))
        {
            result.Errors.Add("Server sessions need a private key.");
        }

        if (string.IsNullOrWhiteSpace(session.VpnAddress))
        {
            result.Errors.Add("Server sessions need a VPN address, for example 10.8.0.1/24.");
        }
        else if (!LooksLikeCidrList(session.VpnAddress))
        {
            result.Errors.Add("Server VPN address must use CIDR format, for example 10.8.0.1/24.");
        }
    }

    private static bool LooksLikeHostNameOrIp(string value)
    {
        var trimmed = value.Trim();

        if (IPAddress.TryParse(trimmed, out _))
        {
            return true;
        }

        return Regex.IsMatch(
            trimmed,
            @"^(?=.{1,253}$)([a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)*[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?$",
            RegexOptions.CultureInvariant);
    }

    private static bool LooksLikeCidrList(string value)
    {
        return value
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .All(LooksLikeCidr);
    }

    private static bool LooksLikeCidr(string value)
    {
        var parts = value.Split('/', StringSplitOptions.TrimEntries);

        if (parts.Length != 2 || !IPAddress.TryParse(parts[0], out var address) || !int.TryParse(parts[1], out var prefix))
        {
            return false;
        }

        var maxPrefix = address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork ? 32 : 128;
        return prefix >= 0 && prefix <= maxPrefix;
    }
}
