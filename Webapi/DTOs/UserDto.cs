namespace WebApi.DTOs;

/// <summary>
/// Outbound shape for a user. Deliberately excludes PasswordHash so a
/// hash never leaves the API, even accidentally.
/// </summary>
public class UserDto
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public int UnitId { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
}
