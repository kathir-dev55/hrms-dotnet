namespace WebApi.DTOs;

/// <summary>
/// Outbound shape after a successful login. Deliberately excludes
/// PasswordHash, matching UserDto's rule that a hash never leaves the API.
/// </summary>
public class LoginResponseDto
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public int UnitId { get; init; }
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiresAtUtc { get; init; }
}
