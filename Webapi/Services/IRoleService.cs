using WebApi.DTOs;

namespace WebApi.Services;

public interface IRoleService
{
    Task<RoleDto> CreateAsync(CreateRoleDto dto, CancellationToken cancellationToken = default);

    /// <summary>Throws KeyNotFoundException if no role with the given id exists.</summary>
    Task<RoleDto> GetByIdAsync(int roleId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Throws KeyNotFoundException if no role with the given id exists.</summary>
    Task<RoleDto> UpdateAsync(int roleId, UpdateRoleDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Throws KeyNotFoundException if the role doesn't exist, or
    /// ArgumentException if the role is still assigned to at least one user.
    /// </summary>
    Task DeleteAsync(int roleId, CancellationToken cancellationToken = default);
}
