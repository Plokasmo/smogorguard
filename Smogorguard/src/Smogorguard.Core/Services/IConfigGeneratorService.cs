using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public interface IConfigGeneratorService
{
    OperationResult<string> Generate(WireGuardConfig config);

    OperationResult<string> GenerateFromSession(VpnSession session);
}
