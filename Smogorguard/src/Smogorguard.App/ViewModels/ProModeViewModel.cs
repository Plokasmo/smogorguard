namespace Smogorguard.App.ViewModels;

public sealed class ProModeViewModel : ScreenViewModelBase
{
    public ProModeViewModel()
        : base("Pro Mode", "Advanced Mode for technical users. These controls are planned, but real network-changing actions are still disabled.")
    {
        AdvancedOptions =
        [
            new("Custom VPN subnet"),
            new("Custom server listen port"),
            new("Client IP assignment"),
            new("Peer allowed IPs"),
            new("Full-tunnel or split-tunnel routing"),
            new("DNS server selection"),
            new("MTU setting"),
            new("Persistent keepalive setting"),
            new("Manual WireGuard config import/export"),
            new("Route table check"),
            new("WireGuard service status check"),
            new("Firewall rule management"),
            new("Kill switch"),
            new("Optional UPnP port forwarding")
        ];
    }

    public IReadOnlyList<ProModeOptionViewModel> AdvancedOptions { get; }

    public string SafetyMessage => "Nothing on this page changes firewall, routing, services, kill switch, UPnP, or admin state yet. When implemented, each action will ask permission first.";

    public string PlanningMessage => "You can check options here to plan the advanced setup. These boxes do not apply changes yet.";
}

public sealed class ProModeOptionViewModel : ViewModelBase
{
    private bool _isSelected;

    public ProModeOptionViewModel(string title)
    {
        Title = title;
    }

    public string Title { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
