using System.Text.Json;
using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public sealed class JsonSessionStoreService : ISessionStoreService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly ISecureStorageService _secureStorageService;

    public JsonSessionStoreService(ISecureStorageService secureStorageService, string? storePath = null)
    {
        _secureStorageService = secureStorageService;
        StorePath = string.IsNullOrWhiteSpace(storePath) ? GetDefaultStorePath() : storePath;
    }

    public string StorePath { get; }

    public OperationResult<IReadOnlyList<VpnSession>> Load()
    {
        try
        {
            if (!File.Exists(StorePath))
            {
                return OperationResult<IReadOnlyList<VpnSession>>.Success([]);
            }

            var json = File.ReadAllText(StorePath);
            var sessions = JsonSerializer.Deserialize<List<VpnSession>>(json, SerializerOptions) ?? [];

            foreach (var session in sessions)
            {
                session.PrivateKey = _secureStorageService.Unprotect(session.ProtectedPrivateKey);
                session.Status = session.IsValid() ? VpnSessionStatus.Ready : VpnSessionStatus.MissingRequiredData;
            }

            return OperationResult<IReadOnlyList<VpnSession>>.Success(sessions);
        }
        catch (Exception exception)
        {
            return OperationResult<IReadOnlyList<VpnSession>>.Failure("Could not load saved sessions.", exception);
        }
    }

    public OperationResult Save(IEnumerable<VpnSession> sessions)
    {
        try
        {
            var directory = Path.GetDirectoryName(StorePath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var now = DateTimeOffset.UtcNow;
            var sessionsToSave = sessions.Select(session =>
            {
                session.UpdatedAt = now;
                session.Status = session.IsValid() ? VpnSessionStatus.Ready : VpnSessionStatus.MissingRequiredData;
                session.ProtectedPrivateKey = _secureStorageService.Protect(session.PrivateKey);
                return session;
            }).ToList();

            var json = JsonSerializer.Serialize(sessionsToSave, SerializerOptions);
            File.WriteAllText(StorePath, json);
            return OperationResult.Success("Sessions saved.");
        }
        catch (Exception exception)
        {
            return OperationResult.Failure("Could not save sessions.", exception);
        }
    }

    public static string GetDefaultStorePath()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, "Smogorguard", "sessions", "sessions.json");
    }
}
