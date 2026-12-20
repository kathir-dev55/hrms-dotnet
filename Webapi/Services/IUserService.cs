using WebApi.DTOs;

namespace WebApi.Services;

/// <summary>
/// User CRUD orchestration. Callers are trusted to have already validated
/// input (the Controller runs FluentValidation before calling in) — this
/// layer focuses on the write/read flow and password hashing, not re-checking
/// what was already validated at the boundary.
/// </summary>
public interface IUserService
{
    Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default);

    /// <summary>Throws KeyNotFoundException if no user with the given id exists.</summary>
    Task<UserDto> GetByIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Throws KeyNotFoundException if no user with the given id exists.</summary>
    Task<UserDto> UpdateAsync(int userId, UpdateUserDto dto, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes by setting IsActive to false. Throws KeyNotFoundException if missing.</summary>
    Task DeactivateAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Throws KeyNotFoundException if the user doesn't exist, or
    /// UnauthorizedAccessException if CurrentPassword doesn't match.
    /// </summary>
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto, CancellationToken cancellationToken = default);
}
