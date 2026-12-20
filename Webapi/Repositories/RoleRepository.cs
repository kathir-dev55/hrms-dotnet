using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _context;

    public RoleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default)
    {
        Role? role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == roleId, cancellationToken);
        return role;
    }

    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<Role> roles = await _context.Roles.OrderBy(r => r.RoleId).ToListAsync(cancellationToken);
        return roles;
    }

    public async Task AddAsync(Role role, CancellationToken cancellationToken = default)
    {
        await _context.Roles.AddAsync(role, cancellationToken);
    }

    public void Update(Role role)
    {
        _context.Roles.Update(role);
    }

    public void Remove(Role role)
    {
        _context.Roles.Remove(role);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int rowsAffected = await _context.SaveChangesAsync(cancellationToken);
        return rowsAffected;
    }

    public async Task<bool> RoleNameExistsAsync(string roleName, int? excludeRoleId = null, CancellationToken cancellationToken = default)
    {
        bool exists = await _context.Roles.AnyAsync(
            r => r.RoleName == roleName && (excludeRoleId == null || r.RoleId != excludeRoleId),
            cancellationToken);
        return exists;
    }

    public async Task<bool> IsRoleInUseAsync(int roleId, CancellationToken cancellationToken = default)
    {
        bool inUse = await _context.Users.AnyAsync(u => u.RoleId == roleId, cancellationToken);
        return inUse;
    }
}
