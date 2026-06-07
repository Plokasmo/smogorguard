using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Serilog;
using Smogorguard.App.Infrastructure;
using Smogorguard.Core.Models;
using Smogorguard.Core.Services;

namespace Smogorguard.App.ViewModels;

public sealed class SessionsViewModel : ScreenViewModelBase
{
    private readonly ISessionStoreService _sessionStoreService;
    private readonly IConfigGeneratorService _configGeneratorService;
    private readonly IWireGuardConfigParser _configParser;
    private readonly IVpnSessionValidator _sessionValidator;
    private VpnSession? _selectedSession;
    private bool _isSettingsSectionVisible = true;
    private string _statusMessage = string.Empty;
    private string _selectedSessionValidationText = "Select a session to validate it.";

    public SessionsViewModel()
        : this(
            new JsonSessionStoreService(new DpapiSecureStorageService()),
            new ConfigGeneratorService(),
            new WireGuardConfigParser(),
            new VpnSessionValidator())
    {
    }

    public SessionsViewModel(
        ISessionStoreService sessionStoreService,
        IConfigGeneratorService configGeneratorService,
        IWireGuardConfigParser configParser,
        IVpnSessionValidator sessionValidator)
        : base("Sessions", "Create and manage saved VPN sessions. Tunnel control is not implemented yet.")
    {
        _sessionStoreService = sessionStoreService;
        _configGeneratorService = configGeneratorService;
        _configParser = configParser;
        _sessionValidator = sessionValidator;

        Sessions = [];
        SessionTypes = Enum.GetValues<VpnSessionType>();

        AddSessionCommand = new RelayCommand(AddSession);
        DuplicateSessionCommand = new RelayCommand(DuplicateSelectedSession);
        DeleteSessionCommand = new RelayCommand(DeleteSelectedSession);
        SaveSessionsCommand = new RelayCommand(SaveSessions);
        ReloadSessionsCommand = new RelayCommand(ReloadSessions);
        ImportConfigCommand = new RelayCommand(ImportConfig);
        ExportConfigCommand = new RelayCommand(ExportConfig);
        ValidateSelectedSessionCommand = new RelayCommand(ValidateSelectedSession);
        ShowSettingsSectionCommand = new RelayCommand(ShowSettingsSection);
        ShowConnectionSectionCommand = new RelayCommand(ShowConnectionSection);
        SetSelectedSessionClientCommand = new RelayCommand(SetSelectedSessionClient);
        SetSelectedSessionServerCommand = new RelayCommand(SetSelectedSessionServer);
        UseSplitTunnelAllowedIpsCommand = new RelayCommand(UseSplitTunnelAllowedIps);
        UseFullTunnelAllowedIpsCommand = new RelayCommand(UseFullTunnelAllowedIps);

        ReloadSessions();
    }

    public ObservableCollection<VpnSession> Sessions { get; }

    public IReadOnlyList<VpnSessionType> SessionTypes { get; }

    public string SessionStorePath => _sessionStoreService.StorePath;

    public VpnSession? SelectedSession
    {
        get => _selectedSession;
        set
        {
            if (SetProperty(ref _selectedSession, value))
            {
                RefreshSelectedSessionValidation();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string SelectedSessionValidationText
    {
        get => _selectedSessionValidationText;
        private set => SetProperty(ref _selectedSessionValidationText, value);
    }

    public Visibility SettingsSectionVisibility => _isSettingsSectionVisible ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ConnectionSectionVisibility => _isSettingsSectionVisible ? Visibility.Collapsed : Visibility.Visible;

    public string SelectedSessionTypeSummary => SelectedSession is null
        ? "No session selected."
        : SelectedSession.Type == VpnSessionType.Server
            ? "Server session: this PC is planned to host the VPN."
            : "Client session: this PC is planned to connect to a VPN server.";

    public string AllowedIpHelpText => "Allowed IPs are comma-separated CIDR ranges. Use 10.8.0.0/24 for split tunnel, or 0.0.0.0/0, ::/0 for full tunnel.";

    public string ConnectionStatusText => "Connection controls are not implemented yet. Import/export and validation are safe to use.";

    public Visibility ValidateSelectedSessionButtonVisibility => SelectedSession is not null && SelectedSession.Status != VpnSessionStatus.Ready
        ? Visibility.Visible
        : Visibility.Collapsed;

    public ICommand AddSessionCommand { get; }

    public ICommand DuplicateSessionCommand { get; }

    public ICommand DeleteSessionCommand { get; }

    public ICommand SaveSessionsCommand { get; }

    public ICommand ReloadSessionsCommand { get; }

    public ICommand ImportConfigCommand { get; }

    public ICommand ExportConfigCommand { get; }

    public ICommand ValidateSelectedSessionCommand { get; }

    public ICommand ShowSettingsSectionCommand { get; }

    public ICommand ShowConnectionSectionCommand { get; }

    public ICommand SetSelectedSessionClientCommand { get; }

    public ICommand SetSelectedSessionServerCommand { get; }

    public ICommand UseSplitTunnelAllowedIpsCommand { get; }

    public ICommand UseFullTunnelAllowedIpsCommand { get; }

    private void ReloadSessions()
    {
        var result = _sessionStoreService.Load();

        if (result.IsFailure || result.Value is null)
        {
            StatusMessage = result.Message ?? "Could not load sessions.";
            Log.Warning(result.Exception, "Could not load sessions.");
            return;
        }

        Sessions.Clear();

        foreach (var session in result.Value)
        {
            Sessions.Add(session);
        }

        SelectedSession = Sessions.FirstOrDefault();
        StatusMessage = Sessions.Count == 0
            ? "No sessions saved yet."
            : $"Loaded {Sessions.Count} saved session(s).";
    }

    private void AddSession()
    {
        var session = new VpnSession
        {
            Name = $"Session {Sessions.Count + 1}",
            Type = VpnSessionType.Client,
            Status = VpnSessionStatus.Draft,
            AllowedIPs = "10.8.0.0/24",
            ServerPort = 51820,
            PersistentKeepalive = 25
        };

        Sessions.Add(session);
        SelectedSession = session;
        ShowSettingsSection();
        StatusMessage = "Created a draft session. Save when the required fields are filled.";
    }

    private void DuplicateSelectedSession()
    {
        if (SelectedSession is null)
        {
            StatusMessage = "Select a session to duplicate.";
            return;
        }

        var duplicate = SelectedSession.Duplicate();
        Sessions.Add(duplicate);
        SelectedSession = duplicate;
        StatusMessage = "Duplicated selected session.";
    }

    private void DeleteSelectedSession()
    {
        if (SelectedSession is null)
        {
            StatusMessage = "Select a session to delete.";
            return;
        }

        var selectedIndex = Sessions.IndexOf(SelectedSession);
        Sessions.Remove(SelectedSession);
        SelectedSession = Sessions.Count == 0 ? null : Sessions[Math.Max(0, selectedIndex - 1)];
        StatusMessage = "Deleted selected session. Save to persist this change.";
    }

    private void SaveSessions()
    {
        var result = _sessionStoreService.Save(Sessions);
        StatusMessage = result.Message ?? (result.IsSuccess ? "Sessions saved." : "Could not save sessions.");
        RefreshSelectedSessionValidation();

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not save sessions.");
        }
    }

    private void ImportConfig()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Import WireGuard client config",
            Filter = "WireGuard config (*.conf)|*.conf|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        var configText = File.ReadAllText(dialog.FileName);
        var sessionName = Path.GetFileNameWithoutExtension(dialog.FileName);
        var result = _configParser.ParseClientSession(configText, sessionName);

        if (result.IsFailure || result.Value is null)
        {
            StatusMessage = result.Message ?? "Could not import config.";
            Log.Warning(result.Exception, "Could not import WireGuard config from {FileName}.", dialog.FileName);
            return;
        }

        Sessions.Add(result.Value);
        SelectedSession = result.Value;
        SaveSessions();
        StatusMessage = $"Imported {Path.GetFileName(dialog.FileName)}.";
    }

    private void ExportConfig()
    {
        if (SelectedSession is null)
        {
            StatusMessage = "Select a session to export.";
            return;
        }

        var result = _configGeneratorService.GenerateFromSession(SelectedSession);

        if (result.IsFailure || string.IsNullOrWhiteSpace(result.Value))
        {
            StatusMessage = result.Message ?? "Could not export selected session.";
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Export WireGuard config",
            FileName = $"{SanitizeFileName(SelectedSession.Name)}.conf",
            Filter = "WireGuard config (*.conf)|*.conf|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        File.WriteAllText(dialog.FileName, result.Value);
        StatusMessage = $"Exported {Path.GetFileName(dialog.FileName)}.";
    }

    private void ValidateSelectedSession()
    {
        RefreshSelectedSessionValidation();
        StatusMessage = "Validated selected session.";
    }

    private void ShowSettingsSection()
    {
        SetSectionVisibility(isSettingsVisible: true);
    }

    private void ShowConnectionSection()
    {
        SetSectionVisibility(isSettingsVisible: false);
    }

    private void SetSelectedSessionClient()
    {
        SetSelectedSessionType(VpnSessionType.Client);
    }

    private void SetSelectedSessionServer()
    {
        SetSelectedSessionType(VpnSessionType.Server);
    }

    private void SetSelectedSessionType(VpnSessionType type)
    {
        if (SelectedSession is null)
        {
            StatusMessage = "Select a session first.";
            return;
        }

        SelectedSession.Type = type;

        if (type == VpnSessionType.Server)
        {
            SelectedSession.VpnAddress = string.IsNullOrWhiteSpace(SelectedSession.VpnAddress) ? "10.8.0.1/24" : SelectedSession.VpnAddress;
            SelectedSession.PersistentKeepalive = null;
        }
        else
        {
            SelectedSession.VpnAddress = string.IsNullOrWhiteSpace(SelectedSession.VpnAddress) ? "10.8.0.2/32" : SelectedSession.VpnAddress;
            SelectedSession.PersistentKeepalive ??= 25;
        }

        OnPropertyChanged(nameof(SelectedSession));
        OnPropertyChanged(nameof(SelectedSessionTypeSummary));
        RefreshSelectedSessionValidation();
        StatusMessage = $"Session type set to {type}.";
    }

    private void UseSplitTunnelAllowedIps()
    {
        if (SelectedSession is null)
        {
            StatusMessage = "Select a session first.";
            return;
        }

        SelectedSession.AllowedIPs = "10.8.0.0/24";
        SelectedSession.FullTunnelEnabled = false;
        OnPropertyChanged(nameof(SelectedSession));
        RefreshSelectedSessionValidation();
        StatusMessage = "Allowed IPs set for split tunnel.";
    }

    private void UseFullTunnelAllowedIps()
    {
        if (SelectedSession is null)
        {
            StatusMessage = "Select a session first.";
            return;
        }

        SelectedSession.AllowedIPs = "0.0.0.0/0, ::/0";
        SelectedSession.FullTunnelEnabled = true;
        OnPropertyChanged(nameof(SelectedSession));
        RefreshSelectedSessionValidation();
        StatusMessage = "Allowed IPs set for full tunnel preference. Real routing changes still require confirmation later.";
    }

    private void SetSectionVisibility(bool isSettingsVisible)
    {
        if (_isSettingsSectionVisible == isSettingsVisible)
        {
            return;
        }

        _isSettingsSectionVisible = isSettingsVisible;
            OnPropertyChanged(nameof(SettingsSectionVisibility));
            OnPropertyChanged(nameof(ConnectionSectionVisibility));
            OnPropertyChanged(nameof(ValidateSelectedSessionButtonVisibility));
        }

    private void RefreshSelectedSessionValidation()
    {
        if (SelectedSession is null)
        {
            SelectedSessionValidationText = "Select a session to validate it.";
            OnPropertyChanged(nameof(SelectedSessionTypeSummary));
            return;
        }

        var result = _sessionValidator.Validate(SelectedSession);
        SelectedSession.Status = result.IsValid ? VpnSessionStatus.Ready : VpnSessionStatus.MissingRequiredData;
        OnPropertyChanged(nameof(ValidateSelectedSessionButtonVisibility));

        if (result.AllMessages.Count == 0)
        {
            SelectedSessionValidationText = "Session looks ready for config export. Tunnel control is still not implemented.";
            OnPropertyChanged(nameof(SelectedSessionTypeSummary));
            return;
        }

        SelectedSessionValidationText = string.Join(Environment.NewLine, result.AllMessages);
        OnPropertyChanged(nameof(SelectedSessionTypeSummary));
    }

    private static string SanitizeFileName(string value)
    {
        var invalidCharacters = Path.GetInvalidFileNameChars();
        return string.Concat(value.Select(character => invalidCharacters.Contains(character) ? '-' : character));
    }
}
