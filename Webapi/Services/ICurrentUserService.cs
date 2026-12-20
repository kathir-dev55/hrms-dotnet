namespace WebApi.Services;

/// <summary>Reads identity details for the currently authenticated request from the JWT claims on HttpContext.User.</summary>
public interface ICurrentUserService
{
    int? UserId { get; }
    string? Username { get; }
    int? RoleId { get; }
}
