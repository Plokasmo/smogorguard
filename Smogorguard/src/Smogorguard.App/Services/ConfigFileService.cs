using System.IO;
using Smogorguard.Core.Models;

namespace Smogorguard.App.Services;

public sealed class ConfigFileService
{
    public string ConfigDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Smogorguard",
        "configs");

    public OperationResult<string> SaveConfig(string name, string configText)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(configText))
            {
                return OperationResult<string>.Failure("Config text is empty.");
            }

            Directory.CreateDirectory(ConfigDirectory);
            var fileName = $"{SanitizeFileName(name)}.conf";
            var configPath = Path.Combine(ConfigDirectory, fileName);
            File.WriteAllText(configPath, configText);
            return OperationResult<string>.Success(configPath, "Config saved.");
        }
        catch (Exception exception)
        {
            return OperationResult<string>.Failure("Could not save config file.", exception);
        }
    }

    public static string SanitizeFileName(string value)
    {
        var invalidCharacters = Path.GetInvalidFileNameChars();
        var sanitized = string.Concat(value.Select(character => invalidCharacters.Contains(character) ? '-' : character)).Trim();
        return string.IsNullOrWhiteSpace(sanitized) ? "smogorguard-tunnel" : sanitized;
    }
}
