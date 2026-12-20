namespace WebApi.DTOs;

/// <summary>
/// Inbound shape for user creation. Carries a plain-text Password, which
/// the service layer hashes before it ever touches the database.
/// </summary>
public class CreateUserDto
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public int UnitId { get; init; }
}
