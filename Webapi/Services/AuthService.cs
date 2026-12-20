using Microsoft.AspNetCore.Identity;
using WebApi.DTOs;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(dto.Username, cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("Login failed: username {Username} was not found.", dto.Username);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }
        Console.WriteLine("here it comes");

        if (!user.IsActive)
        {
            Console.WriteLine("password error");
            _logger.LogWarning("Login failed: user {UserId} ({Username}) is inactive.", user.UserId, user.Username);
            throw new UnauthorizedAccessException("Invalid username or password.");

        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            Console.WriteLine("password error");
            _logger.LogWarning("Login failed: invalid password for user {UserId} ({Username}).", user.UserId, user.Username);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        //var (token, expiresAtUtc) = _tokenService.GenerateToken(user);
        TokenResult tokenResult = _tokenService.GenerateToken(user);


        _logger.LogInformation("User {UserId} ({Username}) logged in successfully.", user.UserId, user.Username);

        return new LoginResponseDto
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            RoleId = user.RoleId,
            UnitId = user.UnitId,
            Token = tokenResult.Token,
            ExpiresAtUtc = tokenResult.ExpiresAtUtc
        };
    }


}
