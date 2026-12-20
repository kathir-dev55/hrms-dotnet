namespace WebApi.Authorization;

/// <summary>
/// Names of the authorization policies registered in
/// DependencyInjectionConfiguration.AddAppAuthorization. Referencing this
/// constant from [Authorize(Policy = PolicyNames.AdminOnly)] avoids typing
/// the raw string "AdminOnly" in multiple controllers.
/// </summary>
public static class PolicyNames
{
    public const string AdminOnly = "AdminOnly";
}
