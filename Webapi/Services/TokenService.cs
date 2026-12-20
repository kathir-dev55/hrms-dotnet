
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebApi.Configurations;
using WebApi.DTOs;
using WebApi.Models;

namespace WebApi.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public TokenResult GenerateToken(User user)
    {
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("RoleId", user.RoleId.ToString()),
            new Claim("UnitId", user.UnitId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        //return (tokenString, expiresAtUtc);
        return new TokenResult
        {
            Token = tokenString,
            ExpiresAtUtc = expiresAtUtc
        };
    }
}
//I use the JwtSecurityToken class to generate JWT tokens.First, I read JWT configuration using IOptions<JwtSettings>.
//    Then I create user claims, configure a symmetric signing key and HMAC-SHA256 signing credentials.After that,
//I create the JWT with issuer, audience, claims and expiration time. Finally, I use JwtSecurityTokenHandler().
//  WriteToken() to convert it into a string and return it to the client.
