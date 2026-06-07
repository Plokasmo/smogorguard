using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public interface IWireGuardKeyService
{
    OperationResult<WireGuardKeyPair> GenerateKeyPair();
}
