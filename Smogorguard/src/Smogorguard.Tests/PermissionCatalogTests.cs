using Smogorguard.Core.Models;
using Smogorguard.Core.Services;
using Xunit;

namespace Smogorguard.Tests;

public sealed class PermissionCatalogTests
{
    [Theory]
    [InlineData(PermissionCategory.DependencyInstall)]
    [InlineData(PermissionCategory.AdminElevation)]
    [InlineData(PermissionCategory.WireGuardTunnel)]
    [InlineData(PermissionCategory.Firewall)]
    [InlineData(PermissionCategory.Routing)]
    [InlineData(PermissionCategory.FullTunnel)]
    [InlineData(PermissionCategory.KillSwitch)]
    [InlineData(PermissionCategory.Upnp)]
    public void RequiredConfirmationsContainSafetySensitiveCategories(PermissionCategory category)
    {
        Assert.Contains(PermissionCatalog.RequiredConfirmations, requirement => requirement.Category == category);
    }
}
