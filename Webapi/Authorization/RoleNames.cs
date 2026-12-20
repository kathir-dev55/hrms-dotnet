namespace WebApi.Authorization;

/// <summary>
/// Canonical role name strings used by authorization policies. Kept as named
/// constants (instead of RoleId numbers) so policies read as "Admin can do X"
/// rather than "RoleId 1 can do X" — the actual RoleId for a role can change,
/// but its name is the stable thing policies should depend on.
/// </summary>
public static class RoleNames
{
    public const string Admin = "Admin";
}
