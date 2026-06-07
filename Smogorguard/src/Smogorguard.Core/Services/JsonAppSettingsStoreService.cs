using System.Text.Json;
using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public sealed class JsonAppSettingsStoreService : IAppSettingsStoreService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public JsonAppSettingsStoreService(string? settingsPath = null)
    {
        SettingsPath = string.IsNullOrWhiteSpace(settingsPath) ? GetDefaultSettingsPath() : settingsPath;
    }

    public string SettingsPath { get; }

    public OperationResult<AppSettings> Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return OperationResult<AppSettings>.Success(new AppSettings());
            }

            var json = File.ReadAllText(SettingsPath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, SerializerOptions) ?? new AppSettings();
            return OperationResult<AppSettings>.Success(settings);
        }
        catch (Exception exception)
        {
            return OperationResult<AppSettings>.Failure("Could not load app settings.", exception);
        }
    }

    public OperationResult Save(AppSettings settings)
    {
        try
        {
            var directory = Path.GetDirectoryName(SettingsPath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(settings, SerializerOptions);
            File.WriteAllText(SettingsPath, json);
            return OperationResult.Success("Settings saved.");
        }
        catch (Exception exception)
        {
            return OperationResult.Failure("Could not save app settings.", exception);
        }
    }

    public static string GetDefaultSettingsPath()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, "Smogorguard", "settings", "settings.json");
    }
}
