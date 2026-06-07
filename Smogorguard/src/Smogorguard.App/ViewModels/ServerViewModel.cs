using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Serilog;
using Smogorguard.App.Infrastructure;
using Smogorguard.App.Services;
using Smogorguard.Core.Models;
using Smogorguard.Core.Services;

namespace Smogorguard.App.ViewModels;

public sealed class ServerViewModel : ScreenViewModelBase
{
    private readonly IConfigGeneratorService _configGeneratorService;
    private readonly ISessionStoreService _sessionStoreService;
    private readonly IWireGuardKeyService _wireGuardKeyService;
    private readonly ConfigFileService _configFileService;
    private readonly FirewallRuleService _firewallRuleService;
    private readonly WireGuardTunnelService _wireGuardTunnelService;
    private string _serverName = "Home VPN Server";
    private string _publicEndpoint = string.Empty;
    private int _listenPort = 51820;
    private string _serverVpnAddress = "10.8.0.1/24";
    private int _maximumClients = 5;
    private string _serverPrivateKey = string.Empty;
    private string _serverPublicKey = string.Empty;
    private string _firstClientName = "Client 1";
    private string _firstClientVpnAddress = "10.8.0.2/32";
    private string _firstClientPublicKey = string.Empty;
    private string _firstClientPrivateKey = string.Empty;
    private string _statusMessage = "Enter the server endpoint clients will connect to.";
    private string _generatedServerConfig = string.Empty;
    private string _generatedClientConfig = string.Empty;
    private string _savedServerConfigPath = string.Empty;
    private string _savedClientConfigPath = string.Empty;
    private string _serverTunnelName = string.Empty;

    public ServerViewModel()
        : this(
            new ConfigGeneratorService(),
            new JsonSessionStoreService(new DpapiSecureStorageService()),
            new WireGuardKeyService(),
            new ConfigFileService(),
            new FirewallRuleService(),
            new WireGuardTunnelService())
    {
    }

    public ServerViewModel(
        IConfigGeneratorService configGeneratorService,
        ISessionStoreService sessionStoreService,
        IWireGuardKeyService wireGuardKeyService)
        : this(
            configGeneratorService,
            sessionStoreService,
            wireGuardKeyService,
            new ConfigFileService(),
            new FirewallRuleService(),
            new WireGuardTunnelService())
    {
    }

    public ServerViewModel(
        IConfigGeneratorService configGeneratorService,
        ISessionStoreService sessionStoreService,
        IWireGuardKeyService wireGuardKeyService,
        ConfigFileService configFileService,
        FirewallRuleService firewallRuleService,
        WireGuardTunnelService wireGuardTunnelService)
        : base("Server", "Set up this PC as the WireGuard server endpoint. Generate configs first, then choose the real Windows actions you want to run.")
    {
        _configGeneratorService = configGeneratorService;
        _sessionStoreService = sessionStoreService;
        _wireGuardKeyService = wireGuardKeyService;
        _configFileService = configFileService;
        _firewallRuleService = firewallRuleService;
        _wireGuardTunnelService = wireGuardTunnelService;
        ValidateCommand = new RelayCommand(Validate);
        GenerateConfigCommand = new RelayCommand(GenerateConfig);
        SaveDraftSessionCommand = new RelayCommand(SaveDraftSession);
        GenerateServerKeysCommand = new RelayCommand(GenerateServerKeys);
        GenerateFirstClientKeysCommand = new RelayCommand(GenerateFirstClientKeys);
        SaveConfigFilesCommand = new RelayCommand(SaveConfigFiles);
        OpenFirewallRuleCommand = new RelayCommand(OpenFirewallRule);
        RemoveFirewallRuleCommand = new RelayCommand(RemoveFirewallRule);
        InstallServerTunnelCommand = new RelayCommand(InstallServerTunnel);
        RemoveServerTunnelCommand = new RelayCommand(RemoveServerTunnel);
    }

    public string ServerName
    {
        get => _serverName;
        set => SetProperty(ref _serverName, value);
    }

    public string PublicEndpoint
    {
        get => _publicEndpoint;
        set => SetProperty(ref _publicEndpoint, value);
    }

    public int ListenPort
    {
        get => _listenPort;
        set => SetProperty(ref _listenPort, value);
    }

    public string ServerVpnAddress
    {
        get => _serverVpnAddress;
        set => SetProperty(ref _serverVpnAddress, value);
    }

    public int MaximumClients
    {
        get => _maximumClients;
        set => SetProperty(ref _maximumClients, value);
    }

    public string ServerPrivateKey
    {
        get => _serverPrivateKey;
        set => SetProperty(ref _serverPrivateKey, value);
    }

    public string ServerPublicKey
    {
        get => _serverPublicKey;
        set => SetProperty(ref _serverPublicKey, value);
    }

    public string FirstClientName
    {
        get => _firstClientName;
        set => SetProperty(ref _firstClientName, value);
    }

    public string FirstClientVpnAddress
    {
        get => _firstClientVpnAddress;
        set => SetProperty(ref _firstClientVpnAddress, value);
    }

    public string FirstClientPublicKey
    {
        get => _firstClientPublicKey;
        set => SetProperty(ref _firstClientPublicKey, value);
    }

    public string FirstClientPrivateKey
    {
        get => _firstClientPrivateKey;
        set => SetProperty(ref _firstClientPrivateKey, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string GeneratedServerConfig
    {
        get => _generatedServerConfig;
        private set => SetProperty(ref _generatedServerConfig, value);
    }

    public string GeneratedClientConfig
    {
        get => _generatedClientConfig;
        private set => SetProperty(ref _generatedClientConfig, value);
    }

    public string SavedServerConfigPath
    {
        get => _savedServerConfigPath;
        private set => SetProperty(ref _savedServerConfigPath, value);
    }

    public string SavedClientConfigPath
    {
        get => _savedClientConfigPath;
        private set => SetProperty(ref _savedClientConfigPath, value);
    }

    public string ServerTunnelName
    {
        get => _serverTunnelName;
        private set => SetProperty(ref _serverTunnelName, value);
    }

    public string SafetyMessage => "Saving config files is a normal user action. Opening the firewall or installing/removing a WireGuard tunnel will ask here first, then Windows UAC will ask again.";

    public ICommand ValidateCommand { get; }

    public ICommand GenerateConfigCommand { get; }

    public ICommand SaveDraftSessionCommand { get; }

    public ICommand GenerateServerKeysCommand { get; }

    public ICommand GenerateFirstClientKeysCommand { get; }

    public ICommand SaveConfigFilesCommand { get; }

    public ICommand OpenFirewallRuleCommand { get; }

    public ICommand RemoveFirewallRuleCommand { get; }

    public ICommand InstallServerTunnelCommand { get; }

    public ICommand RemoveServerTunnelCommand { get; }

    private void Validate()
    {
        var messages = ValidateInputs();
        StatusMessage = messages.Count == 0
            ? "Server settings look valid for draft config generation."
            : string.Join(" ", messages);
    }

    private void GenerateServerKeys()
    {
        var result = _wireGuardKeyService.GenerateKeyPair();

        if (result.IsFailure || result.Value is null)
        {
            StatusMessage = result.Message ?? "Could not generate server keys.";
            return;
        }

        ServerPrivateKey = result.Value.PrivateKey;
        ServerPublicKey = result.Value.PublicKey;
        StatusMessage = "Generated server keys using official WireGuard tools.";
    }

    private void GenerateFirstClientKeys()
    {
        var result = _wireGuardKeyService.GenerateKeyPair();

        if (result.IsFailure || result.Value is null)
        {
            StatusMessage = result.Message ?? "Could not generate client keys.";
            return;
        }

        FirstClientPrivateKey = result.Value.PrivateKey;
        FirstClientPublicKey = result.Value.PublicKey;
        StatusMessage = "Generated first client keys using official WireGuard tools.";
    }

    private void GenerateConfig()
    {
        var messages = ValidateInputs();

        if (messages.Count > 0)
        {
            StatusMessage = string.Join(" ", messages);
            return;
        }

        var serverConfig = new WireGuardConfig
        {
            PrivateKey = ServerPrivateKey.Trim(),
            Address = ServerVpnAddress.Trim(),
            ListenPort = ListenPort
        };

        if (!string.IsNullOrWhiteSpace(FirstClientPublicKey))
        {
            serverConfig.Peers.Add(new PeerConfig
            {
                Name = FirstClientName.Trim(),
                PublicKey = FirstClientPublicKey.Trim(),
                AllowedIPs = FirstClientVpnAddress.Trim()
            });
        }

        var serverResult = _configGeneratorService.Generate(serverConfig);

        if (serverResult.IsFailure || string.IsNullOrWhiteSpace(serverResult.Value))
        {
            StatusMessage = serverResult.Message ?? "Could not generate server config.";
            return;
        }

        GeneratedServerConfig = serverResult.Value;
        GeneratedClientConfig = GenerateClientConfigPreview();
        StatusMessage = "Generated server config preview. No system changes were made.";
    }

    private void SaveDraftSession()
    {
        var session = new VpnSession
        {
            Name = string.IsNullOrWhiteSpace(ServerName) ? "Home VPN Server" : ServerName.Trim(),
            Type = VpnSessionType.Server,
            ServerAddress = PublicEndpoint.Trim(),
            ServerPort = ListenPort,
            VpnAddress = ServerVpnAddress.Trim(),
            PrivateKey = ServerPrivateKey.Trim(),
            ClientPublicKey = FirstClientPublicKey.Trim(),
            AllowedIPs = "10.8.0.0/24"
        };

        var loadResult = _sessionStoreService.Load();
        var sessions = loadResult.Value?.ToList() ?? [];
        sessions.Add(session);

        var saveResult = _sessionStoreService.Save(sessions);
        StatusMessage = saveResult.Message ?? (saveResult.IsSuccess ? "Saved server draft session." : "Could not save server draft session.");

        if (saveResult.IsFailure)
        {
            Log.Warning(saveResult.Exception, "Could not save server draft session.");
        }
    }

    private void SaveConfigFiles()
    {
        if (!EnsureConfigPreviewGenerated())
        {
            return;
        }

        var serverResult = _configFileService.SaveConfig(ServerName, GeneratedServerConfig);

        if (serverResult.IsFailure || string.IsNullOrWhiteSpace(serverResult.Value))
        {
            StatusMessage = serverResult.Message ?? "Could not save server config file.";
            Log.Warning(serverResult.Exception, "Could not save server config file.");
            return;
        }

        SavedServerConfigPath = serverResult.Value;
        ServerTunnelName = WireGuardTunnelService.GetTunnelNameFromConfigPath(SavedServerConfigPath);
        var messages = new List<string> { $"Server config saved: {SavedServerConfigPath}" };

        if (GeneratedClientConfig.Contains("[Interface]", StringComparison.OrdinalIgnoreCase))
        {
            var clientResult = _configFileService.SaveConfig(FirstClientName, GeneratedClientConfig);

            if (clientResult.IsSuccess && !string.IsNullOrWhiteSpace(clientResult.Value))
            {
                SavedClientConfigPath = clientResult.Value;
                messages.Add($"First client config saved: {SavedClientConfigPath}");
            }
            else
            {
                messages.Add(clientResult.Message ?? "Could not save first client config.");
                Log.Warning(clientResult.Exception, "Could not save first client config file.");
            }
        }

        StatusMessage = string.Join(" ", messages);
    }

    private void OpenFirewallRule()
    {
        if (ListenPort is < 1 or > 65535)
        {
            StatusMessage = "Listen port must be between 1 and 65535 before opening a firewall rule.";
            return;
        }

        if (!Confirm(
            "Open Firewall Port",
            $"Allow inbound UDP traffic on port {ListenPort}? This changes Windows Firewall and may show a UAC prompt."))
        {
            StatusMessage = "Firewall change cancelled.";
            return;
        }

        var result = _firewallRuleService.OpenUdpPort(ListenPort);
        StatusMessage = result.Message ?? (result.IsSuccess ? $"Opened UDP port {ListenPort}." : $"Could not open UDP port {ListenPort}.");

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not open WireGuard UDP firewall rule.");
        }
    }

    private void RemoveFirewallRule()
    {
        if (!Confirm(
            "Remove Firewall Rule",
            $"Remove the Smogorguard inbound UDP firewall rule for port {ListenPort}? This changes Windows Firewall and may show a UAC prompt."))
        {
            StatusMessage = "Firewall removal cancelled.";
            return;
        }

        var result = _firewallRuleService.RemoveUdpPortRule(ListenPort);
        StatusMessage = result.Message ?? (result.IsSuccess ? $"Removed UDP firewall rule for port {ListenPort}." : $"Could not remove UDP firewall rule for port {ListenPort}.");

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not remove WireGuard UDP firewall rule.");
        }
    }

    private void InstallServerTunnel()
    {
        if (!EnsureServerConfigSaved())
        {
            return;
        }

        if (!Confirm(
            "Install Server Tunnel",
            $"Install the WireGuard tunnel service from this config?\n\n{SavedServerConfigPath}\n\nWindows may show a UAC prompt."))
        {
            StatusMessage = "Server tunnel install cancelled.";
            return;
        }

        var result = _wireGuardTunnelService.InstallTunnel(SavedServerConfigPath);
        StatusMessage = result.Message ?? (result.IsSuccess ? $"Installed server tunnel: {ServerTunnelName}" : "Could not install server tunnel.");

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not install server tunnel.");
        }
    }

    private void RemoveServerTunnel()
    {
        var tunnelName = !string.IsNullOrWhiteSpace(ServerTunnelName)
            ? ServerTunnelName
            : !string.IsNullOrWhiteSpace(SavedServerConfigPath)
                ? WireGuardTunnelService.GetTunnelNameFromConfigPath(SavedServerConfigPath)
                : ConfigFileService.SanitizeFileName(ServerName);

        if (!Confirm(
            "Remove Server Tunnel",
            $"Remove the WireGuard tunnel service named '{tunnelName}'? Windows may show a UAC prompt."))
        {
            StatusMessage = "Server tunnel removal cancelled.";
            return;
        }

        var result = _wireGuardTunnelService.RemoveTunnel(tunnelName);
        StatusMessage = result.Message ?? (result.IsSuccess ? $"Removed server tunnel: {tunnelName}" : $"Could not remove server tunnel: {tunnelName}.");

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not remove server tunnel.");
        }
    }

    private string GenerateClientConfigPreview()
    {
        if (string.IsNullOrWhiteSpace(FirstClientPrivateKey) || string.IsNullOrWhiteSpace(ServerPublicKey))
        {
            return "Enter the first client private key and server public key to preview a matching client config.";
        }

        var clientConfig = new WireGuardConfig
        {
            PrivateKey = FirstClientPrivateKey.Trim(),
            Address = FirstClientVpnAddress.Trim(),
            Peers =
            [
                new PeerConfig
                {
                    PublicKey = ServerPublicKey.Trim(),
                    AllowedIPs = "10.8.0.0/24",
                    Endpoint = $"{PublicEndpoint.Trim()}:{ListenPort}",
                    PersistentKeepalive = 25
                }
            ]
        };

        var result = _configGeneratorService.Generate(clientConfig);
        return result.Value ?? result.Message ?? "Could not generate client config preview.";
    }

    private List<string> ValidateInputs()
    {
        var messages = new List<string>();

        if (string.IsNullOrWhiteSpace(PublicEndpoint) || !LooksLikeHostNameOrIp(PublicEndpoint))
        {
            messages.Add("Server endpoint must be an IPv4 address, IPv6 address, domain, or DDNS hostname clients can reach.");
        }

        if (ListenPort is < 1 or > 65535)
        {
            messages.Add("Listen port must be between 1 and 65535.");
        }

        if (MaximumClients is < 1 or > 254)
        {
            messages.Add("Maximum clients must be between 1 and 254.");
        }

        if (!LooksLikeCidr(ServerVpnAddress))
        {
            messages.Add("Server VPN address must use CIDR format, for example 10.8.0.1/24.");
        }

        if (!string.IsNullOrWhiteSpace(FirstClientVpnAddress) && !LooksLikeCidr(FirstClientVpnAddress))
        {
            messages.Add("First client VPN address must use CIDR format, for example 10.8.0.2/32.");
        }

        if (string.IsNullOrWhiteSpace(ServerPrivateKey))
        {
            messages.Add("Server private key is required before config preview generation. Use Generate server keys if WireGuard is installed.");
        }

        if (string.IsNullOrWhiteSpace(ServerPublicKey))
        {
            messages.Add("Server public key is required to create the matching first client config.");
        }

        if (string.IsNullOrWhiteSpace(FirstClientPublicKey))
        {
            messages.Add("First client public key is required so the server can allow that client.");
        }

        if (string.IsNullOrWhiteSpace(FirstClientPrivateKey))
        {
            messages.Add("First client private key is required to create the matching first client config.");
        }

        return messages;
    }

    private bool EnsureServerConfigSaved()
    {
        if (!string.IsNullOrWhiteSpace(SavedServerConfigPath) && File.Exists(SavedServerConfigPath))
        {
            return true;
        }

        SaveConfigFiles();
        return !string.IsNullOrWhiteSpace(SavedServerConfigPath) && File.Exists(SavedServerConfigPath);
    }

    private bool EnsureConfigPreviewGenerated()
    {
        if (GeneratedServerConfig.Contains("[Interface]", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        GenerateConfig();
        return GeneratedServerConfig.Contains("[Interface]", StringComparison.OrdinalIgnoreCase);
    }

    private static bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            message,
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning) == MessageBoxResult.Yes;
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
