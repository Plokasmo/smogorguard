using System.IO;
using Smogorguard.Core.Models;

namespace Smogorguard.App.Services;

public sealed class FirewallRuleService
{
    private readonly ElevatedProcessService _elevatedProcessService;

    public FirewallRuleService()
        : this(new ElevatedProcessService())
    {
    }

    public FirewallRuleService(ElevatedProcessService elevatedProcessService)
    {
        _elevatedProcessService = elevatedProcessService;
    }

    public OperationResult OpenUdpPort(int port)
    {
        var netshPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "netsh.exe");
        var ruleName = $"Smogorguard WireGuard UDP {port}";
        var arguments = $"advfirewall firewall add rule name=\"{ruleName}\" dir=in action=allow protocol=UDP localport={port}";
        return _elevatedProcessService.RunElevated(netshPath, arguments);
    }

    public OperationResult RemoveUdpPortRule(int port)
    {
        var netshPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "netsh.exe");
        var ruleName = $"Smogorguard WireGuard UDP {port}";
        var arguments = $"advfirewall firewall delete rule name=\"{ruleName}\" protocol=UDP localport={port}";
        return _elevatedProcessService.RunElevated(netshPath, arguments);
    }
}
