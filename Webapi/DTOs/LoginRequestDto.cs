namespace WebApi.DTOs;

/// <summary>Inbound shape for the login request.</summary>
public class LoginRequestDto
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
    