using Smogorguard.Core.Services;
using Xunit;

namespace Smogorguard.Tests;

public sealed class WireGuardKeyServiceTests
{
    [Fact]
    public void GenerateKeyPairFailsClearlyWhenWgExeIsMissing()
    {
        var service = new WireGuardKeyService(Path.Combine(Path.GetTempPath(), "missing-wg.exe"));

        var result = service.GenerateKeyPair();

        Assert.True(result.IsFailure);
        Assert.Contains("wg.exe", result.Message);
    }
}
