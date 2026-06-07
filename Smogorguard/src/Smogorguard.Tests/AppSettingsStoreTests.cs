using Smogorguard.Core.Models;
using Smogorguard.Core.Services;
using Xunit;

namespace Smogorguard.Tests;

public sealed class AppSettingsStoreTests
{
    [Fact]
    public void SaveAndLoadPersistsAdvancedModeAndConfirmationPolicy()
    {
        var settingsPath = Path.Combine(Path.GetTempPath(), "Smogorguard.Tests", $"{Guid.NewGuid():N}", "settings.json");
        var store = new JsonAppSettingsStoreService(settingsPath);
        var settings = new AppSettings
        {
            AdvancedModeEnabled = true,
            RequireConfirmationForEveryExternalAction = true,
            EnableVerboseLogging = true
        };

        var saveResult = store.Save(settings);
        var loadResult = store.Load();

        Assert.True(saveResult.IsSuccess);
        Assert.True(loadResult.IsSuccess);
        Assert.NotNull(loadResult.Value);
        Assert.True(loadResult.Value.AdvancedModeEnabled);
        Assert.True(loadResult.Value.RequireConfirmationForEveryExternalAction);
        Assert.True(loadResult.Value.EnableVerboseLogging);
    }
}
