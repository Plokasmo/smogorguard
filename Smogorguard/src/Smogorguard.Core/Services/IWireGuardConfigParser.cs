using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public interface IWireGuardConfigParser
{
    OperationResult<WireGuardConfig> Parse(string configText);

    OperationResult<VpnSession> ParseClientSession(string configText, string sessionName);
}
