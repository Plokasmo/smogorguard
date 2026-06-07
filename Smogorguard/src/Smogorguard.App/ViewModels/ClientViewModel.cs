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

public sealed class ClientViewModel : ScreenViewModelBase
{
    private readonly IConfigGeneratorService _configGeneratorService;
    private readonly ISessionStoreService _sessionStoreService;
    private readonly IWireGuardKeyService _wireGuardKeyService;
    private readonly ConfigFileService _configFileService;
    private readonly WireGuardTunnelService _wireGuardTunnelService;
    private string _sessionName = "Home VPN Client";
    private string _serverEndpoint = string.Empty;
    private int _serverPort = 51820;
    private string _serverPublicKey = string.Empty;
    private string _clientPrivateKey = string.Empty;
    private string _clientPublicKey = string.Empty;
    private string _clientVpnAddress = "10.8.0.2/32";
    private string _allowedIPs = "10.8.0.0/24";
    private string _dns = "1.1.1.1";
    private bool _fullTunnelEnabled;
    private string _statusMessage = "Quick setup: enter the server public IP/domain and server public key.";
    private string _generatedClientConfig = string.Empty;
    private string _savedClientConfigPath = string.Empty;
    private string _clientTunnelName = string.Empty;

    public ClientViewModel()
        : this(
            new ConfigGeneratorService(),
            new JsonSessionStoreService(new DpapiSecureStorageService()),
            new WireGuardKeyService(),
            new ConfigFileService(),
            new WireGuardTunnelService())
    {
    }

    public ClientViewModel(
        IConfigGeneratorService configGeneratorService,
        ISessionStoreService sessionStoreService,
        IWireGuardKeyService wireGuardKeyService)
        : this(
            configGeneratorService,
            sessionStoreService,
            wireGuardKeyService,
            new ConfigFileService(),
            new WireGuardTunnelService())
    {
    }

    public ClientViewModel(
        IConfigGeneratorService configGeneratorService,
        ISessionStoreService sessionStoreService,
        IWireGuardKeyService wireGuardKeyService,
        ConfigFileService configFileService,
        WireGuardTunnelService wireGuardTunnelService)
        : base("Client", "Quick client setup for connecting to a public WireGuard server endpoint.")
    {
        _configGeneratorService = configGeneratorService;
        _sessionStoreService = sessionStoreService;
        _wireGuardKeyService = wireGuardKeyService;
        _configFileService = configFileService;
        _wireGuardTunnelService = wireGuardTunnelService;
        GenerateClientKeysCommand = new RelayCommand(GenerateClientKeys);
        UseSplitTunnelAllowedIpsCommand = new RelayCommand(UseSplitTunnelAllowedIps);
        UseFullTunnelAllowedIpsCommand = new RelayCommand(UseFullTunnelAllowedIps);
        ValidateCommand = new RelayCommand(Validate);
        GenerateConfigCommand = new RelayCommand(GenerateConfig);
        SaveDraftSessionCommand = new RelayCommand(SaveDraftSession);
        SaveConfigFileCommand = new RelayCommand(SaveConfigFile);
        InstallClientTunnelCommand = new RelayCommand(InstallClientTunnel);
        RemoveClientTunnelCommand = new RelayCommand(RemoveClientTunnel);
    }

    public string SessionName
    {
        get => _sessionName;
        set => SetProperty(ref _sessionName, value);
    }

    public string ServerEndpoint
    {
        get => _serverEndpoint;
        set => SetProperty(ref _serverEndpoint, value);
    }

    public int ServerPort
    {
        get => _serverPort;
        set => SetProperty(ref _serverPort, value);
    }

    public string ServerPublicKey
    {
        get => _serverPublicKey;
        set => SetProperty(ref _serverPublicKey, value);
    }

    public string ClientPrivateKey
    {
        get => _clientPrivateKey;
        set => SetProperty(ref _clientPrivateKey, value);
    }

    public string ClientPublicKey
    {
        get => _clientPublicKey;
        set => SetProperty(ref _clientPublicKey, value);
    }

    public string ClientVpnAddress
    {
        get => _clientVpnAddress;
        set => SetProperty(ref _clientVpnAddress, value);
    }

    public string AllowedIPs
    {
        get => _allowedIPs;
        set => SetProperty(ref _allowedIPs, value);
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

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string GeneratedClientConfig
    {
        get => _generatedClientConfig;
        private set => SetProperty(ref _generatedClientConfig, value);
    }

    public string SavedClientConfigPath
    {
        get => _savedClientConfigPath;
        private set => SetProperty(ref _savedClientConfigPath, value);
    }

    public string ClientTunnelName
    {
        get => _clientTunnelName;
        private set => SetProperty(ref _clientTunnelName, value);
    }

    public string SafetyMessage => "Saving config files is a normal user action. Installing/removing a WireGuard client tunnel will ask here first, then Windows UAC will ask again.";

    public ICommand GenerateClientKeysCommand { get; }

    public ICommand UseSplitTunnelAllowedIpsCommand { get; }

    public ICommand UseFullTunnelAllowedIpsCommand { get; }

    public ICommand ValidateCommand { get; }

    public ICommand GenerateConfigCommand { get; }

    public ICommand SaveDraftSessionCommand { get; }

    public ICommand SaveConfigFileCommand { get; }

    public ICommand InstallClientTunnelCommand { get; }

    public ICommand RemoveClientTunnelCommand { get; }

    private void GenerateClientKeys()
    {
        var result = _wireGuardKeyService.GenerateKeyPair();

        if (result.IsFailure || result.Value is null)
        {
            StatusMessage = result.Message ?? "Could not generate client keys.";
            return;
        }

        ClientPrivateKey = result.Value.PrivateKey;
        ClientPublicKey = result.Value.PublicKey;
        StatusMessage = "Generated client keys using official WireGuard tools.";
    }

    private void UseSplitTunnelAllowedIps()
    {
        AllowedIPs = "10.8.0.0/24";
        FullTunnelEnabled = false;
        StatusMessage = "Allowed IPs set for split tunnel.";
    }

    private void UseFullTunnelAllowedIps()
    {
        AllowedIPs = "0.0.0.0/0, ::/0";
        FullTunnelEnabled = true;
        StatusMessage = "Allowed IPs set for full tunnel preference. Installing the tunnel still requires confirmation.";
    }

    private void Validate()
    {
        var messages = ValidateInputs();
        StatusMessage = messages.Count == 0
            ? "Client settings look valid for config preview generation."
            : string.Join(" ", messages);
    }

    private void GenerateConfig()
    {
        var messages = ValidateInputs();

        if (messages.Count > 0)
        {
            StatusMessage = string.Join(" ", messages);
            return;
        }

        var result = _configGeneratorService.Generate(CreateClientConfig());
        GeneratedClientConfig = result.Value ?? string.Empty;
        StatusMessage = result.Message ?? (result.IsSuccess ? "Generated client config preview. No tunnel was started." : "Could not generate client config.");
    }

    private void SaveDraftSession()
    {
        var session = new VpnSession
        {
            Name = string.IsNullOrWhiteSpace(SessionName) ? "Home VPN Client" : SessionName.Trim(),
            Type = VpnSessionType.Client,
            ServerAddress = ServerEndpoint.Trim(),
            ServerPort = ServerPort,
            ServerPublicKey = ServerPublicKey.Trim(),
            ClientPublicKey = ClientPublicKey.Trim(),
            PrivateKey = ClientPrivateKey.Trim(),
            VpnAddress = ClientVpnAddress.Trim(),
            AllowedIPs = FullTunnelEnabled ? "0.0.0.0/0, ::/0" : AllowedIPs.Trim(),
            Dns = Dns.Trim(),
            FullTunnelEnabled = FullTunnelEnabled,
            PersistentKeepalive = 25
        };

        var loadResult = _sessionStoreService.Load();
        var sessions = loadResult.Value?.ToList() ?? [];
        sessions.Add(session);

        var saveResult = _sessionStoreService.Save(sessions);
        StatusMessage = saveResult.Message ?? (saveResult.IsSuccess ? "Saved client draft session." : "Could not save client draft session.");

        if (saveResult.IsFailure)
        {
            Log.Warning(saveResult.Exception, "Could not save client draft session.");
        }
    }

    private void SaveConfigFile()
    {
        if (!EnsureConfigPreviewGenerated())
        {
            return;
        }

        var result = _configFileService.SaveConfig(SessionName, GeneratedClientConfig);

        if (result.IsFailure || string.IsNullOrWhiteSpace(result.Value))
        {
            StatusMessage = result.Message ?? "Could not save client config file.";
            Log.Warning(result.Exception, "Could not save client config file.");
            return;
        }

        SavedClientConfigPath = result.Value;
        ClientTunnelName = WireGuardTunnelService.GetTunnelNameFromConfigPath(SavedClientConfigPath);
        StatusMessage = $"Client config saved: {SavedClientConfigPath}";
    }

    private void InstallClientTunnel()
    {
        if (!EnsureClientConfigSaved())
        {
            return;
        }

        if (!Confirm(
            "Install Client Tunnel",
            $"Install the WireGuard tunnel service from this config?\n\n{SavedClientConfigPath}\n\nWindows may show a UAC prompt."))
        {
            StatusMessage = "Client tunnel install cancelled.";
            return;
        }

        var result = _wireGuardTunnelService.InstallTunnel(SavedClientConfigPath);
        StatusMessage = result.Message ?? (result.IsSuccess ? $"Installed client tunnel: {ClientTunnelName}" : "Could not install client tunnel.");

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not install client tunnel.");
        }
    }

    private void RemoveClientTunnel()
    {
        var tunnelName = !string.IsNullOrWhiteSpace(ClientTunnelName)
            ? ClientTunnelName
            : !string.IsNullOrWhiteSpace(SavedClientConfigPath)
                ? WireGuardTunnelService.GetTunnelNameFromConfigPath(SavedClientConfigPath)
                : ConfigFileService.SanitizeFileName(SessionName);

        if (!Confirm(
            "Remove Client Tunnel",
            $"Remove the WireGuard tunnel service named '{tunnelName}'? Windows may show a UAC prompt."))
        {
            StatusMessage = "Client tunnel removal cancelled.";
            return;
        }

        var result = _wireGuardTunnelService.RemoveTunnel(tunnelName);
        StatusMessage = result.Message ?? (result.IsSuccess ? $"Removed client tunnel: {tunnelName}" : $"Could not remove client tunnel: {tunnelName}.");

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not remove client tunnel.");
        }
    }

    private WireGuardConfig CreateClientConfig()
    {
        return new WireGuardConfig
        {
            PrivateKey = ClientPrivateKey.Trim(),
            Address = ClientVpnAddress.Trim(),
            Dns = Dns.Trim(),
            Peers =
            [
                new PeerConfig
                {
                    PublicKey = ServerPublicKey.Trim(),
                    AllowedIPs = FullTunnelEnabled ? "0.0.0.0/0, ::/0" : AllowedIPs.Trim(),
                    Endpoint = $"{ServerEndpoint.Trim()}:{ServerPort}",
                    PersistentKeepalive = 25
                }
            ]
        };
    }

    private List<string> ValidateInputs()
    {
        var messages = new List<string>();

        if (string.IsNullOrWhiteSpace(ServerEndpoint) || !LooksLikeHostNameOrIp(ServerEndpoint))
        {
            messages.Add("Server endpoint must be a public IP address, IPv6 address, domain, or DDNS hostname.");
        }

        if (ServerPort is < 1 or > 65535)
        {
            messages.Add("Server port must be between 1 and 65535.");
        }

        if (string.IsNullOrWhiteSpace(ServerPublicKey))
        {
            messages.Add("Server public key is required. The server setup screen can generate it.");
        }

        if (string.IsNullOrWhiteSpace(ClientPrivateKey))
        {
            messages.Add("Client private key is required. Use Generate client keys if WireGuard is installed.");
        }

        if (!LooksLikeCidr(ClientVpnAddress))
        {
            messages.Add("Client VPN address must use CIDR format, for example 10.8.0.2/32.");
        }

        var allowedIpsToValidate = FullTunnelEnabled ? "0.0.0.0/0, ::/0" : AllowedIPs;

        if (!LooksLikeCidrList(allowedIpsToValidate))
        {
            messages.Add("Allowed IPs must be comma-separated CIDR ranges, for example 10.8.0.0/24 or 0.0.0.0/0, ::/0.");
        }

        return messages;
    }

    private bool EnsureClientConfigSaved()
    {
        if (!string.IsNullOrWhiteSpace(SavedClientConfigPath) && File.Exists(SavedClientConfigPath))
        {
            return true;
        }

        SaveConfigFile();
        return !string.IsNullOrWhiteSpace(SavedClientConfigPath) && File.Exists(SavedClientConfigPath);
    }

    private bool EnsureConfigPreviewGenerated()
    {
        if (GeneratedClientConfig.Contains("[Interface]", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        GenerateConfig();
        return GeneratedClientConfig.Contains("[Interface]", StringComparison.OrdinalIgnoreCase);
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
