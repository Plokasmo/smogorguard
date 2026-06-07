using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using Serilog;
using Smogorguard.App.Infrastructure;
using Smogorguard.App.Services;
using Smogorguard.Core.Models;
using Smogorguard.Core.Services;

namespace Smogorguard.App.ViewModels;

public sealed class SettingsViewModel : ScreenViewModelBase
{
    private readonly IAppSettingsStoreService _settingsStoreService;
    private readonly DebugResetService _debugResetService;
    private AppSettings _settings;
    private string _statusMessage = string.Empty;

    public SettingsViewModel()
        : this(new JsonAppSettingsStoreService(), new DebugResetService())
    {
    }

    public SettingsViewModel(IAppSettingsStoreService settingsStoreService, DebugResetService debugResetService)
        : base("Settings", "Application preferences are saved per user. Advanced mode is optional and safe by default.")
    {
        _settingsStoreService = settingsStoreService;
        _debugResetService = debugResetService;
        SaveCommand = new RelayCommand(Save);
        ReloadCommand = new RelayCommand(Reload);
        FullRestartCommand = new RelayCommand(FullRestart);

        var loadResult = _settingsStoreService.Load();
        _settings = loadResult.Value ?? new AppSettings();
        StatusMessage = loadResult.IsSuccess
            ? "Settings loaded."
            : loadResult.Message ?? "Could not load settings.";
    }

    public AppSettings Settings
    {
        get => _settings;
        private set => SetProperty(ref _settings, value);
    }

    public string SettingsPath => _settingsStoreService.SettingsPath;

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string AdvancedModeDescription => "Easy Mode remains the default. Advanced mode is for technical settings and diagnostics; it does not bypass confirmations.";

    public ICommand SaveCommand { get; }

    public ICommand ReloadCommand { get; }

    public ICommand FullRestartCommand { get; }

    private void Save()
    {
        var result = _settingsStoreService.Save(Settings);
        StatusMessage = result.Message ?? (result.IsSuccess ? "Settings saved." : "Could not save settings.");

        if (result.IsFailure)
        {
            Log.Warning(result.Exception, "Could not save app settings.");
        }
    }

    private void Reload()
    {
        var result = _settingsStoreService.Load();

        if (result.IsFailure || result.Value is null)
        {
            StatusMessage = result.Message ?? "Could not reload settings.";
            Log.Warning(result.Exception, "Could not reload app settings.");
            return;
        }

        Settings = result.Value;
        StatusMessage = "Settings reloaded.";
    }

    private void FullRestart()
    {
        var firstConfirmation = MessageBox.Show(
            "This will delete Smogorguard user settings and saved sessions for this Windows account. The app will not delete WireGuard or system network settings. Continue?",
            "Full restart confirmation",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (firstConfirmation != MessageBoxResult.Yes)
        {
            StatusMessage = "Full restart cancelled.";
            return;
        }

        var secondConfirmation = MessageBox.Show(
            "Are you absolutely sure? Saved sessions and settings will be removed. This cannot be undone from Smogorguard.",
            "Confirm full restart again",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (secondConfirmation != MessageBoxResult.Yes)
        {
            StatusMessage = "Full restart cancelled.";
            return;
        }

        var result = _debugResetService.ResetUserData();
        StatusMessage = result.Message ?? (result.IsSuccess ? "Full restart completed." : "Full restart failed.");

        if (result.IsSuccess)
        {
            Settings = new AppSettings();
            RestartApplication();
        }
        else
        {
            Log.Warning(result.Exception, "Could not complete full restart cleanup.");
        }
    }

    private static void RestartApplication()
    {
        var processPath = Environment.ProcessPath;

        if (string.IsNullOrWhiteSpace(processPath))
        {
            MessageBox.Show(
                "Smogorguard cleaned user settings and sessions, but could not determine the app path to restart automatically. Please reopen the app manually.",
                "Restart Smogorguard",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Application.Current.Shutdown();
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = processPath,
            UseShellExecute = true
        });
        Application.Current.Shutdown();
    }
}
