using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public interface ISessionStoreService
{
    string StorePath { get; }

    OperationResult<IReadOnlyList<VpnSession>> Load();

    OperationResult Save(IEnumerable<VpnSession> sessions);
}
