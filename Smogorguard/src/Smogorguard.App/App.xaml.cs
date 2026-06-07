using System.Windows;
using System.Windows.Threading;
using System.IO;
using Serilog;
using Smogorguard.App.Services;
using Smogorguard.App.ViewModels;

namespace Smogorguard.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        ConfigureLogging();

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

        Log.Information("Smogorguard started.");

        var mainWindow = new MainWindow
        {
            DataContext = new MainWindowViewModel()
        };

        mainWindow.Show();
        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("Smogorguard stopped.");
        Log.CloseAndFlush();
        base.OnExit(e);
    }

    private static void ConfigureLogging()
    {
        var logFilePath = LogFileLocator.GetLogFilePath();
        var logDirectory = Path.GetDirectoryName(logFilePath);

        if (!string.IsNullOrWhiteSpace(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                logFilePath,
                fileSizeLimitBytes: 5_242_880,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: 5,
                shared: true,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }

    private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unhandled dispatcher exception.");
        e.Handled = true;

        MessageBox.Show(
            "Smogorguard hit an unexpected error. Details were written to the app log.",
            "Smogorguard",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            Log.Fatal(exception, "Unhandled application exception.");
        }
        else
        {
            Log.Fatal("Unhandled application exception: {ExceptionObject}", e.ExceptionObject);
        }
    }
}
