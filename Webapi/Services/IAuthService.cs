using WebApi.DTOs;

namespace WebApi.Services;

/// <summary>
/// Authenticates against the existing Users table (no ASP.NET Identity
/// tables involved) and issues a JWT on success.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Throws UnauthorizedAccessException if the username doesn't exist, the
    /// user is inactive, or the password doesn't match.
    /// </summary>
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default);
}
