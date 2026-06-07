using Smogorguard.Core.Models;
using Smogorguard.Core.Services;
using Xunit;

namespace Smogorguard.Tests;

public sealed class SessionStoreTests
{
    [Fact]
    public void SaveProtectsPrivateKeyAndLoadRestoresIt()
    {
        var tempPath = Path.Combine(Path.GetTempPath(), "Smogorguard.Tests", $"{Guid.NewGuid():N}", "sessions.json");
        var secureStorage = new PrefixSecureStorageService();
        var store = new JsonSessionStoreService(secureStorage, tempPath);
        var session = new VpnSession
        {
            Name = "Client",
            Type = VpnSessionType.Client,
            ServerAddress = "vpn.example.com",
            ServerPort = 51820,
            ServerPublicKey = "server-public",
            PrivateKey = "client-private",
            AllowedIPs = "10.8.0.0/24"
        };

        var saveResult = store.Save([session]);
        var savedJson = File.ReadAllText(tempPath);
        var loadResult = store.Load();

        Assert.True(saveResult.IsSuccess);
        Assert.DoesNotContain("\"PrivateKey\"", savedJson);
        Assert.Contains("protected:client-private", savedJson);
        Assert.True(loadResult.IsSuccess);
        Assert.NotNull(loadResult.Value);
        var loadedSession = Assert.Single(loadResult.Value);
        Assert.Equal("client-private", loadedSession.PrivateKey);
    }

    private sealed class PrefixSecureStorageService : ISecureStorageService
    {
        public string Protect(string plainText) => string.IsNullOrEmpty(plainText) ? string.Empty : $"protected:{plainText}";

        public string Unprotect(string protectedText) => protectedText.StartsWith("protected:", StringComparison.Ordinal)
            ? protectedText["protected:".Length..]
            : protectedText;
    }
}
