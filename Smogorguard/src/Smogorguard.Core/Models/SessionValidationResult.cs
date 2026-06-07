namespace Smogorguard.Core.Models;

public sealed class SessionValidationResult
{
    public bool IsValid => Errors.Count == 0;

    public List<string> Errors { get; } = [];

    public List<string> Warnings { get; } = [];

    public IReadOnlyList<string> AllMessages => Errors.Concat(Warnings).ToList();
}
