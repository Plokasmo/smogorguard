using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public interface IAppSettingsStoreService
{
    string SettingsPath { get; }

    OperationResult<AppSettings> Load();

    OperationResult Save(AppSettings settings);
}
