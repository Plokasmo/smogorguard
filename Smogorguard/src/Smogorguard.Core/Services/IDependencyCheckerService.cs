using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public interface IDependencyCheckerService
{
    DependencyStatus Check();
}
