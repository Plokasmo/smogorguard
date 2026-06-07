using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Smogorguard.Core.Models;

public sealed class VpnSession : INotifyPropertyChanged
{
    private string _name = "New session";
    private VpnSessionStatus _status = VpnSessionStatus.Draft;

    public event PropertyChangedEventHandler? PropertyChanged;

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public VpnSessionType Type { get; set; } = VpnSessionType.Client;

    public VpnSessionStatus Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string ServerAddress { get; set; } = string.Empty;

    public int ServerPort { get; set; } = 51820;

    public string ServerPublicKey { get; set; } = string.Empty;

    public string ClientPublicKey { get; set; } = string.Empty;

    [JsonIgnore]
    public string PrivateKey { get; set; } = string.Empty;

    public string ProtectedPrivateKey { get; set; } = string.Empty;

    public string VpnAddress { get; set; } = string.Empty;

    public string AllowedIPs { get; set; } = "10.8.0.0/24";

    public string Dns { get; set; } = string.Empty;

    public int? Mtu { get; set; }

    public int? PersistentKeepalive { get; set; } = 25;

    public bool FullTunnelEnabled { get; set; }

    public bool KillSwitchEnabled { get; set; }

    public bool AutoStartEnabled { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastConnectionTime { get; set; }

    public DateTimeOffset? LastHandshakeTime { get; set; }

    public long? BytesReceived { get; set; }

    public long? BytesSent { get; set; }

    public bool IsValid()
    {
        return Type switch
        {
            VpnSessionType.Client => !string.IsNullOrWhiteSpace(Name)
                && !string.IsNullOrWhiteSpace(ServerAddress)
                && ServerPort is > 0 and <= 65535
                && !string.IsNullOrWhiteSpace(ServerPublicKey)
                && !string.IsNullOrWhiteSpace(PrivateKey)
                && !string.IsNullOrWhiteSpace(VpnAddress)
                && !string.IsNullOrWhiteSpace(AllowedIPs),
            VpnSessionType.Server => !string.IsNullOrWhiteSpace(Name)
                && ServerPort is > 0 and <= 65535
                && !string.IsNullOrWhiteSpace(PrivateKey),
            _ => false
        };
    }

    public VpnSession Duplicate()
    {
        return new VpnSession
        {
            Id = Guid.NewGuid(),
            Name = $"{Name} Copy",
            Type = Type,
            Status = Status,
            ServerAddress = ServerAddress,
            ServerPort = ServerPort,
            ServerPublicKey = ServerPublicKey,
            ClientPublicKey = ClientPublicKey,
            PrivateKey = PrivateKey,
            ProtectedPrivateKey = ProtectedPrivateKey,
            VpnAddress = VpnAddress,
            AllowedIPs = AllowedIPs,
            Dns = Dns,
            Mtu = Mtu,
            PersistentKeepalive = PersistentKeepalive,
            FullTunnelEnabled = FullTunnelEnabled,
            KillSwitchEnabled = KillSwitchEnabled,
            AutoStartEnabled = AutoStartEnabled,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
