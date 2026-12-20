namespace WebApi.Configurations;

/// <summary>
/// Strongly typed binding of the "Jwt" appsettings section. Bound once via
/// IOptions&lt;JwtSettings&gt; so the secret/issuer/audience/expiration live in
/// configuration rather than being hard-coded in the token service.
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpirationMinutes { get; init; } = 60;
}
