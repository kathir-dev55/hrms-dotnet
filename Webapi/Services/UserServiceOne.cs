using Microsoft.AspNetCore.Identity;
using System.Runtime.InteropServices;
using WebApi.DTOs;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Services
{
    public class UserServiceOne : IUserService
    {

        private readonly IPasswordHasher<User> _passwordHasher;

        private readonly IUserRepository _userRepository;

        private readonly ILogger<UserServiceOne> _logger;

        public UserServiceOne(IPasswordHasher<User> passwordHasher, IUserRepository userRepository, ILogger<UserServiceOne> logger)
        {
            _passwordHasher = passwordHasher;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            var user = new User
            {
                Username = dto.Username,
                FullName = dto.FullName,
                Email = dto.Email,
                RoleId = dto.RoleId,
                UnitId = dto.UnitId,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.AddAsync(user, cancellationToken);
            await _userRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created user {UserId} ({Username})", user.UserId, user.Username);
            return MapToDto(user);
        }

        public async Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {

            var user = await _userRepository.GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException($"the given user Id:{id} Is Not Found Please Check and Confirm");

            return MapToDto(user);

        }

        public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken)
        {

            var user = await _userRepository.GetAllAsync(cancellationToken);

            return user.Select(MapToDto).ToList();
        }


        public async Task<UserDto> UpdateAsync(int userid, UpdateUserDto dto, CancellationToken cancellationToken)
        {

            var user = await _userRepository.GetByIdAsync(userid, cancellationToken);

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.IsActive = dto.IsActive;
            user.RoleId = dto.RoleId;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return MapToDto(user);

        }

        public async Task DeactivateAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken) ?? throw new KeyNotFoundException($"User {userId} was not found."); ;

            user.IsActive = false;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync(cancellationToken);


        }

        public async Task ChangePasswordAsync(int userid, ChangePasswordDto dto,CancellationToken cancellationtoken)
        {

            var user = await _userRepository.GetByIdAsync(userid) ?? throw new KeyNotFoundException($"the given {userid} is Not found");

            var verifyPassword = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.CurrentPassword);

            if (verifyPassword == PasswordVerificationResult.Failed)
            {

                throw new UnauthorizedAccessException("Password Verification failed");
            }

            var newPassword = _passwordHasher.HashPassword(user, dto.NewPassword);

            user.PasswordHash = newPassword;
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync(cancellationtoken);


        }

        public static UserDto MapToDto(User user)
        {

            var res=new UserDto
            {
                Username=user.Username,
                FullName=user.FullName,
                Email=user.Email,
                IsActive=user.IsActive,
                UnitId=user.UnitId,
                RoleId=user.RoleId,
                CreatedDate=user.CreatedDate


            };

            return res;
        }
    }
}
