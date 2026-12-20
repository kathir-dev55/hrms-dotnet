using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Authorization;

/// <summary>
/// Runs once per request, right after the JWT has been validated and its
/// claims turned into a ClaimsPrincipal, but before any [Authorize] check
/// runs. The token only carries the raw "RoleId" claim (see TokenService),
/// so this class is the single place that looks up the matching Role row
/// and adds the standard ClaimTypes.Role claim with the role's name. That
/// is what lets policies use RequireRole("Admin") instead of hard-coding a
/// RoleId number, and it keeps that lookup out of controllers/services.
/// </summary>
public class RoleClaimsTransformer : IClaimsTransformation
{
    private readonly IRoleRepository _roleRepository;

    public RoleClaimsTransformer(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        bool alreadyHasRoleClaim = principal.HasClaim(IsRoleClaim);
        if (alreadyHasRoleClaim)
        {
            return principal;
        }

        string? roleIdText = principal.FindFirstValue("RoleId");
        if (roleIdText == null)
        {
            return principal;
        }

        int roleId;
        bool parsed = int.TryParse(roleIdText, out roleId);
        if (!parsed)
        {
            return principal;
        }

        Role? role = await _roleRepository.GetByIdAsync(roleId);
        if (role == null)
        {
            return principal;
        }

        ClaimsIdentity roleIdentity = new ClaimsIdentity();
        Claim roleClaim = new Claim(ClaimTypes.Role, role.RoleName);
        roleIdentity.AddClaim(roleClaim);
        principal.AddIdentity(roleIdentity);

        return principal;
    }

    private static bool IsRoleClaim(Claim claim)
    {
        return claim.Type == ClaimTypes.Role;
    }
}
    //          REQUEST
    //             │
    //             ▼
    //       JWT Authentication
    //             │
    //             ▼
    //    Read claims from JWT
    //             │
    //             ▼
    //    RoleId = 1
    //             │
    //             ▼
    //   RoleClaimsTransformer
    //             │
    //             ▼
    //    Database lookup
    //             │
    //             ▼
    //     RoleId 1 = Admin
    //             │
    //             ▼
    //    Add Role = Admin
    //             │
    //             ▼
    //     HttpContext.User
    //             │
    //             ▼
    //       Authorization
    //             │
    //             ▼
    //     AdminOnly policy
    //             │
    //             ▼
    //     RequireRole("Admin")
    //             │
    //             ▼
    //    Does user have Admin?
    //          /       \
    //        YES        NO
    //         ↓          ↓
    //    Controller     403