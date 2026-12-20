using WebApi.Models;

namespace WebApi.Repositories;

/// <summary>
/// Data access contract for Role. Not based on IGenericRepository&lt;T&gt;
/// because Role does not inherit BaseEntity (see Models/Role.cs), same
/// reasoning as IUserRepository.
/// </summary>
public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Role role, CancellationToken cancellationToken = default);
    void Update(Role role);
    void Remove(Role role);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<bool> RoleNameExistsAsync(string roleName, int? excludeRoleId = null, CancellationToken cancellationToken = default);

    /// <summary>True if at least one User row currently references this RoleId.</summary>
    Task<bool> IsRoleInUseAsync(int roleId, CancellationToken cancellationToken = default);
}
