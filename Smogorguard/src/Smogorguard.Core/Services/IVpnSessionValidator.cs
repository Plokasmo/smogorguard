using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public interface IVpnSessionValidator
{
    SessionValidationResult Validate(VpnSession session);
}
