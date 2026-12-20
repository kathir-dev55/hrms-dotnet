using WebApi.DTOs;
using WebApi.Models;

namespace WebApi.Services;

/// <summary>Generates signed JWTs for authenticated users. Split out of IAuthService so token construction stays a single responsibility.</summary>
public interface ITokenService
{
    /// <summary>Builds a signed JWT for the given user and returns it alongside its UTC expiration.</summary>
   TokenResult GenerateToken(User user);
}
