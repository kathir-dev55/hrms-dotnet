namespace WebApi.DTOs;

/// <summary>
/// Inbound shape for editing a user. UserId comes from the route, not the
/// body. Password is intentionally absent — use ChangePasswordDto for that.
/// </summary>
public class UpdateUserDto
{
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public int UnitId { get; init; }
    public bool IsActive { get; init; }
}
