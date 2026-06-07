using System.IO;
using System.Windows.Input;
using Microsoft.Win32;
using Smogorguard.App.Infrastructure;
using Smogorguard.App.Services;

namespace Smogorguard.App.ViewModels;

public sealed class LogsViewModel : ScreenViewModelBase
{
    private readonly LogReader _logReader;
    private string _logText = string.Empty;
    private string _statusText = string.Empty;

    public LogsViewModel()
        : this(new LogReader())
    {
    }

    public LogsViewModel(LogReader logReader)
        : base("Logs", "Read-only view of the current Smogorguard application log file.")
    {
        _logReader = logReader;
        RefreshCommand = new RelayCommand(Refresh);
        ExportCommand = new RelayCommand(Export);
        Refresh();
    }

    public string LogFilePath => _logReader.LogFilePath;

    public string LogText
    {
        get => _logText;
        private set => SetProperty(ref _logText, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public ICommand RefreshCommand { get; }

    public ICommand ExportCommand { get; }

    private void Refresh()
    {
        var result = _logReader.Read();

        LogText = result.IsSuccess
            ? result.Value ?? string.Empty
            : $"{result.Message}{Environment.NewLine}{result.Exception?.Message}";

        StatusText = $"Last refreshed {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss}";
    }

    private void Export()
    {
        Refresh();

        var dialog = new SaveFileDialog
        {
            Title = "Export Smogorguard logs",
            FileName = $"smogorguard-log-{DateTimeOffset.Now:yyyyMMdd-HHmmss}.txt",
            Filter = "Text file (*.txt)|*.txt|Log file (*.log)|*.log|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        File.WriteAllText(dialog.FileName, LogText);
        StatusText = $"Exported logs to {dialog.FileName}";
    }
}
