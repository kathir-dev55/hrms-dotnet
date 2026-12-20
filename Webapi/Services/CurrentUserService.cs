using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace WebApi.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? UserId => TryGetInt(ClaimTypes.NameIdentifier);

    public string? Username => _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);

    public int? RoleId => TryGetInt("RoleId");

    private int? TryGetInt(string claimType)
    {
        var value = _httpContextAccessor.HttpContext?.User.FindFirstValue(claimType);
        return int.TryParse(value, out var result) ? result : null;
    }
}
