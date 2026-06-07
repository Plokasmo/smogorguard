using Smogorguard.Core.Models;
using Smogorguard.Core.Services;
using System.Windows.Input;
using Smogorguard.App.Infrastructure;

namespace Smogorguard.App.ViewModels;

public sealed class DashboardViewModel : ScreenViewModelBase
{
    private readonly IDependencyCheckerService _dependencyCheckerService;
    private readonly ISessionStoreService _sessionStoreService;
    private readonly IWireGuardStatusService _wireGuardStatusService;
    private DependencyStatus _dependencyStatus = new();
    private int _savedSessionCount;
    private string _connectionState = string.Empty;

    public DashboardViewModel()
        : this(
            new DependencyCheckerService(),
            new JsonSessionStoreService(new DpapiSecureStorageService()),
            new WireGuardStatusService())
    {
    }

    public DashboardViewModel(
        IDependencyCheckerService dependencyCheckerService,
        ISessionStoreService sessionStoreService,
        IWireGuardStatusService wireGuardStatusService)
        : base("Dashboard", "Connection state and startup checks appear here.")
    {
        _dependencyCheckerService = dependencyCheckerService;
        _sessionStoreService = sessionStoreService;
        _wireGuardStatusService = wireGuardStatusService;
        RefreshStatusCommand = new RelayCommand(RefreshStatus);
        RefreshStatus();
    }

    public DependencyStatus DependencyStatus
    {
        get => _dependencyStatus;
        private set
        {
            if (SetProperty(ref _dependencyStatus, value))
            {
                OnPropertyChanged(nameof(WindowsStatus));
                OnPropertyChanged(nameof(AdminStatus));
                OnPropertyChanged(nameof(WireGuardStatus));
                OnPropertyChanged(nameof(WireGuardCliStatus));
                OnPropertyChanged(nameof(LogWriteStatus));
                OnPropertyChanged(nameof(SessionWriteStatus));
            }
        }
    }

    public int SavedSessionCount
    {
        get => _savedSessionCount;
        private set
        {
            if (SetProperty(ref _savedSessionCount, value))
            {
                OnPropertyChanged(nameof(ConnectionSummary));
            }
        }
    }

    public string ConnectionState
    {
        get => _connectionState;
        private set => SetProperty(ref _connectionState, value);
    }

    public ICommand RefreshStatusCommand { get; }

    public string ConnectionSummary => SavedSessionCount == 0
        ? "No saved sessions yet."
        : $"{SavedSessionCount} saved session(s). WireGuard status is read from wg.exe when available.";

    public string WindowsStatus => DependencyStatus.IsWindows ? "Windows detected" : "Unsupported platform";

    public string AdminStatus => DependencyStatus.IsAdministrator
        ? "Running as administrator"
        : "Running as a normal user. Admin will only be requested for privileged actions.";

    public string WireGuardStatus => DependencyStatus.WireGuardInstalled
        ? $"WireGuard found: {DependencyStatus.WireGuardExecutablePath}"
        : "WireGuard for Windows is not installed or was not found. The app can open, but VPN actions stay disabled.";

    public string WireGuardCliStatus => DependencyStatus.WireGuardCliAvailable
        ? $"WireGuard key tool found: {DependencyStatus.WireGuardCliPath}"
        : "WireGuard key tool wg.exe was not found. Key generation is disabled until WireGuard is installed.";

    public string LogWriteStatus => DependencyStatus.CanWriteLogs
        ? "User log directory is writable"
        : "User log directory is not writable";

    public string SessionWriteStatus => DependencyStatus.CanWriteSessions
        ? "User session directory is writable"
        : "User session directory is not writable";

    private void RefreshStatus()
    {
        DependencyStatus = _dependencyCheckerService.Check();
        var sessionsResult = _sessionStoreService.Load();
        SavedSessionCount = sessionsResult.Value?.Count ?? 0;
        ConnectionState = _wireGuardStatusService.GetStatusSummary();
    }
}
