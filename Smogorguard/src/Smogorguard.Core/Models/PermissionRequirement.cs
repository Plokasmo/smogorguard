namespace Smogorguard.Core.Models;

public sealed class PermissionRequirement
{
    public PermissionRequirement(PermissionCategory category, string title, string reason)
    {
        Category = category;
        Title = title;
        Reason = reason;
    }

    public PermissionCategory Category { get; }

    public string Title { get; }

    public string Reason { get; }
}
