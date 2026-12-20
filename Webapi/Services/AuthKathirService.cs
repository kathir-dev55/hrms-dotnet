using Microsoft.AspNetCore.Identity;
using System.Runtime.InteropServices;
using WebApi.DTOs;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Services
{
    public class AuthKathirService : IAuthKathirService
    {

        private readonly IUserRepository _userRepository;

        private readonly ILogger<AuthKathirService> _logger;

        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;


        public AuthKathirService(IUserRepository userRepository, IPasswordHasher<User> passwordhasher, ITokenService tokenService, ILogger<AuthKathirService> logger)
        {

            _userRepository = userRepository;
            _logger = logger;
            _passwordHasher = passwordhasher;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto,CancellationToken cancellationToken)
        {

            var user = await _userRepository.GetByUsernameAsync(dto.Username);

            if (user is null)
            {
                _logger.LogWarning("Login User Details not found");
                throw new UnauthorizedAccessException("Login User Details Are Not found");
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("Login failed: user {UserId} ({Username}) is inactive.", user.UserId, user.Username);
                throw new UnauthorizedAccessException("Invalid username or password.");

            }

            var verifiedPassword = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (verifiedPassword == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");

            }

        TokenResult tokenResult = _tokenService.GenerateToken(user);
            _logger.LogInformation($"{user.Username} password has been created successfully");









            return new LoginResponseDto {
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
}
