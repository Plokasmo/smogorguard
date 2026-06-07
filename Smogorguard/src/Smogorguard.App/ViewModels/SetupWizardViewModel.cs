using System.Windows;
using System.Windows.Input;
using System.Net;
using System.Text.RegularExpressions;
using Serilog;
using Smogorguard.App.Infrastructure;
using Smogorguard.Core.Models;
using Smogorguard.Core.Services;

namespace Smogorguard.App.ViewModels;

public sealed class SetupWizardViewModel : ScreenViewModelBase
{
    private readonly ISessionStoreService _sessionStoreService;
    private readonly IDependencyCheckerService _dependencyCheckerService;
    private readonly IVpnSessionValidator _sessionValidator;
    private int _currentStepIndex;
    private VpnSessionType _selectedSessionType = VpnSessionType.Client;
    private string _sessionName = "My VPN";
    private string _serverAddress = string.Empty;
    private int _serverPort = 51820;
    private string _vpnAddress = "10.8.0.2/32";
    private string _allowedIPs = "10.8.0.0/24";
    private string _dns = "1.1.1.1";
    private bool _fullTunnelEnabled;
    private string _statusMessage = "Choose a role to begin.";
    private DependencyStatus _dependencyStatus;

    public SetupWizardViewModel()
        : this(
            new JsonSessionStoreService(new DpapiSecureStorageService()),
            new DependencyCheckerService(),
            new VpnSessionValidator())
    {
    }

    public SetupWizardViewModel(
        ISessionStoreService sessionStoreService,
        IDependencyCheckerService dependencyCheckerService,
        IVpnSessionValidator sessionValidator)
        : base("Setup Wizard", "Easy Mode creates a safe draft session first. Real VPN actions will ask before doing anything external.")
    {
        _sessionStoreService = sessionStoreService;
        _dependencyCheckerService = dependencyCheckerService;
        _sessionValidator = sessionValidator;
        _dependencyStatus = _dependencyCheckerService.Check();

        Steps =
        [
            "1. Choose role",
            "2. Check this PC",
            "3. Enter basics",
            "4. Review and create"
        ];
        SessionTypes = Enum.GetValues<VpnSessionType>();
        PermissionRequirements = PermissionCatalog.RequiredConfirmations;

        BackCommand = new RelayCommand(Back);
        NextCommand = new RelayCommand(Next);
        SelectClientRoleCommand = new RelayCommand(SelectClientRole);
        SelectServerRoleCommand = new RelayCommand(SelectServerRole);
        RefreshDependencyStatusCommand = new RelayCommand(RefreshDependencyStatus);
        ValidateWizardSettingsCommand = new RelayCommand(ValidateWizardSettings);
        UseSplitTunnelAllowedIpsCommand = new RelayCommand(UseSplitTunnelAllowedIps);
        UseFullTunnelAllowedIpsCommand = new RelayCommand(UseFullTunnelAllowedIps);
        CreateDraftSessionCommand = new RelayCommand(CreateDraftSession);
    }

    public IReadOnlyList<string> Steps { get; }

    public IReadOnlyList<VpnSessionType> SessionTypes { get; }

    public IReadOnlyList<PermissionRequirement> PermissionRequirements { get; }

    public int CurrentStepIndex
    {
        get => _currentStepIndex;
        private set
        {
            if (SetProperty(ref _currentStepIndex, value))
            {
                OnPropertyChanged(nameof(CurrentStepTitle));
                OnPropertyChanged(nameof(CurrentStepHelp));
                OnPropertyChanged(nameof(CurrentStepQuestion));
                OnPropertyChanged(nameof(CurrentStepNumber));
                OnPropertyChanged(nameof(RoleStepVisibility));
                OnPropertyChanged(nameof(DependencyStepVisibility));
                OnPropertyChanged(nameof(BasicsStepVisibility));
                OnPropertyChanged(nameof(ReviewStepVisibility));
                OnPropertyChanged(nameof(ReviewSummary));
                OnPropertyChanged(nameof(NextButtonVisibility));
                OnPropertyChanged(nameof(CreateButtonVisibility));
                OnPropertyChanged(nameof(ValidateButtonVisibility));
            }
        }
    }

    public int CurrentStepNumber => CurrentStepIndex + 1;

    public string CurrentStepTitle => Steps[CurrentStepIndex];

    public string CurrentStepHelp => CurrentStepIndex switch
    {
        0 => "Choose whether this computer should act as the server or as a client connecting to another PC.",
        1 => "Smogorguard checks what is available without changing your system.",
        2 => "Enter only the basics for now. Keys and real tunnel actions come later and will require confirmation.",
        3 => "Create a saved draft session. This does not install WireGuard, start a tunnel, or change Windows networking.",
        _ => string.Empty
    };

    public string CurrentStepQuestion => CurrentStepIndex switch
    {
        0 => "What should this computer do?",
        1 => "Does this PC have the basics Smogorguard needs?",
        2 => "What connection details should be saved?",
        3 => "Ready to save this as a draft session?",
        _ => string.Empty
    };

    public Visibility RoleStepVisibility => CurrentStepIndex == 0 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility DependencyStepVisibility => CurrentStepIndex == 1 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility BasicsStepVisibility => CurrentStepIndex == 2 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ReviewStepVisibility => CurrentStepIndex == 3 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility NextButtonVisibility => CurrentStepIndex < Steps.Count - 1 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility CreateButtonVisibility => CurrentStepIndex == Steps.Count - 1 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ValidateButtonVisibility => CurrentStepIndex == 2 && HasObviousInputProblems()
        ? Visibility.Visible
        : Visibility.Collapsed;

    public VpnSessionType SelectedSessionType
    {
        get => _selectedSessionType;
        set
        {
            if (SetProperty(ref _selectedSessionType, value))
            {
                ApplyRoleDefaults();
                OnPropertyChanged(nameof(SelectedRoleSummary));
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public string SelectedRoleSummary => SelectedSessionType == VpnSessionType.Server
        ? "Server: this PC will host the VPN for other devices."
        : "Client: this PC will connect to a VPN server.";

    public string SessionName
    {
        get => _sessionName;
        set
        {
            if (SetProperty(ref _sessionName, value))
            {
                OnPropertyChanged(nameof(ReviewSummary));
            }
        }
    }

    public string ServerAddress
    {
        get => _serverAddress;
        set
        {
            if (SetProperty(ref _serverAddress, value))
            {
                OnPropertyChanged(nameof(ReviewSummary));
                OnPropertyChanged(nameof(ValidateButtonVisibility));
            }
        }
    }

    public int ServerPort
    {
        get => _serverPort;
        set
        {
            if (SetProperty(ref _serverPort, value))
            {
                OnPropertyChanged(nameof(ReviewSummary));
                OnPropertyChanged(nameof(ValidateButtonVisibility));
            }
        }
    }

    public string VpnAddress
    {
        get => _vpnAddress;
        set
        {
            if (SetProperty(ref _vpnAddress, value))
            {
                OnPropertyChanged(nameof(ValidateButtonVisibility));
            }
        }
    }

    public string AllowedIPs
    {
        get => _allowedIPs;
        set
        {
            if (SetProperty(ref _allowedIPs, value))
            {
                OnPropertyChanged(nameof(ValidateButtonVisibility));
            }
        }
    }

    public string Dns
    {
        get => _dns;
        set => SetProperty(ref _dns, value);
    }

    public bool FullTunnelEnabled
    {
        get => _fullTunnelEnabled;
        set => SetProperty(ref _fullTunnelEnabled, value);
    }

    public DependencyStatus DependencyStatus
    {
        get => _dependencyStatus;
        private set => SetProperty(ref _dependencyStatus, value);
    }

    public string DependencySummary
    {
        get
        {
            var wireGuard = DependencyStatus.WireGuardInstalled ? "WireGuard found" : "WireGuard missing";
            var logAccess = DependencyStatus.CanWriteLogs ? "logs writable" : "logs not writable";
            var sessionAccess = DependencyStatus.CanWriteSessions ? "sessions writable" : "sessions not writable";
            var admin = DependencyStatus.IsAdministrator ? "running as admin" : "normal user mode";
            return $"{wireGuard}; {logAccess}; {sessionAccess}; {admin}.";
        }
    }

    public string PermissionSummary => "Every external action needs a clear yes/no confirmation before Smogorguard does it.";

    public string ReviewSummary => $"{SelectedSessionType} draft named \"{SessionName}\" on port {ServerPort}. This only saves a draft session.";

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ICommand BackCommand { get; }

    public ICommand NextCommand { get; }

    public ICommand SelectClientRoleCommand { get; }

    public ICommand SelectServerRoleCommand { get; }

    public ICommand RefreshDependencyStatusCommand { get; }

    public ICommand ValidateWizardSettingsCommand { get; }

    public ICommand UseSplitTunnelAllowedIpsCommand { get; }

    public ICommand UseFullTunnelAllowedIpsCommand { get; }

    public ICommand CreateDraftSessionCommand { get; }

    private void Back()
    {
        if (CurrentStepIndex > 0)
        {
            CurrentStepIndex--;
            StatusMessage = CurrentStepHelp;
        }
    }

    private void Next()
    {
        if (CurrentStepIndex < Steps.Count - 1)
        {
            CurrentStepIndex++;
            StatusMessage = CurrentStepHelp;
        }
    }

    private void SelectClientRole()
    {
        SelectedSessionType = VpnSessionType.Client;
        StatusMessage = SelectedRoleSummary;
    }

    private void SelectServerRole()
    {
        SelectedSessionType = VpnSessionType.Server;
        StatusMessage = SelectedRoleSummary;
    }

    private void RefreshDependencyStatus()
    {
        DependencyStatus = _dependencyCheckerService.Check();
        OnPropertyChanged(nameof(DependencySummary));
        StatusMessage = "Dependency check refreshed. No system changes were made.";
    }

    private void ValidateWizardSettings()
    {
        var session = CreateSessionFromWizard();
        var validation = _sessionValidator.Validate(session);

        StatusMessage = validation.AllMessages.Count == 0
            ? "Settings look valid for a draft session. No system changes were made."
            : string.Join(" ", validation.AllMessages);
    }

    private void UseSplitTunnelAllowedIps()
    {
        AllowedIPs = "10.8.0.0/24";
        FullTunnelEnabled = false;
        OnPropertyChanged(nameof(ValidateButtonVisibility));
        StatusMessage = "Allowed IPs set for split tunnel.";
    }

    private void UseFullTunnelAllowedIps()
    {
        AllowedIPs = "0.0.0.0/0, ::/0";
        FullTunnelEnabled = true;
        OnPropertyChanged(nameof(ValidateButtonVisibility));
        StatusMessage = "Allowed IPs set for full tunnel preference. Real routing changes still require confirmation later.";
    }

    private void CreateDraftSession()
    {
        var session = CreateSessionFromWizard();
        var validation = _sessionValidator.Validate(session);
        session.Status = validation.IsValid ? VpnSessionStatus.Ready : VpnSessionStatus.MissingRequiredData;

        var loadResult = _sessionStoreService.Load();
        var sessions = loadResult.Value?.ToList() ?? [];
        sessions.Add(session);

        var saveResult = _sessionStoreService.Save(sessions);

        if (saveResult.IsFailure)
        {
            StatusMessage = saveResult.Message ?? "Could not save draft session.";
            Log.Warning(saveResult.Exception, "Could not save setup wizard draft session.");
            return;
        }

        var validationSummary = validation.AllMessages.Count == 0
            ? "It already has the basic fields for export."
            : $"It still needs attention: {string.Join(" ", validation.AllMessages)}";
        StatusMessage = $"Draft session saved. {validationSummary}";
    }

    private VpnSession CreateSessionFromWizard()
    {
        return new VpnSession
        {
            Name = string.IsNullOrWhiteSpace(SessionName) ? "My VPN" : SessionName.Trim(),
            Type = SelectedSessionType,
            ServerAddress = ServerAddress.Trim(),
            ServerPort = ServerPort,
            VpnAddress = VpnAddress.Trim(),
            AllowedIPs = FullTunnelEnabled ? "0.0.0.0/0, ::/0" : AllowedIPs.Trim(),
            Dns = Dns.Trim(),
            FullTunnelEnabled = FullTunnelEnabled,
            PersistentKeepalive = SelectedSessionType == VpnSessionType.Client ? 25 : null
        };
    }

    private void ApplyRoleDefaults()
    {
        if (SelectedSessionType == VpnSessionType.Server)
        {
            SessionName = "Home VPN Server";
            VpnAddress = "10.8.0.1/24";
            AllowedIPs = "10.8.0.0/24";
            FullTunnelEnabled = false;
        }
        else
        {
            SessionName = "Home VPN Client";
            VpnAddress = "10.8.0.2/32";
            AllowedIPs = "10.8.0.0/24";
        }
    }

    private bool HasObviousInputProblems()
    {
        return ServerPort is < 1 or > 65535
            || (!string.IsNullOrWhiteSpace(ServerAddress) && !LooksLikeHostNameOrIp(ServerAddress))
            || (!string.IsNullOrWhiteSpace(VpnAddress) && !LooksLikeCidrList(VpnAddress))
            || (!string.IsNullOrWhiteSpace(AllowedIPs) && !LooksLikeCidrList(AllowedIPs));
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
