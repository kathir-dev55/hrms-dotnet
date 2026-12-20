using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class UnitRepository : IUnitRepository
{
    private readonly ApplicationDbContext _context;

    public UnitRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit?> GetByIdAsync(int unitId, CancellationToken cancellationToken = default)
    {
        Unit? unit = await _context.Units.FirstOrDefaultAsync(u => u.UnitId == unitId, cancellationToken);
        return unit;
    }

    public async Task<IReadOnlyList<Unit>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // Ordered by name because the main consumer is the Unit dropdown on the Employee screen.
        List<Unit> units = await _context.Units.OrderBy(u => u.UnitName).ToListAsync(cancellationToken);
        return units;
    }

    public async Task AddAsync(Unit unit, CancellationToken cancellationToken = default)
    {
        await _context.Units.AddAsync(unit, cancellationToken);
    }

    public void Update(Unit unit)
    {
        _context.Units.Update(unit);
    }

    public void Remove(Unit unit)
    {
        _context.Units.Remove(unit);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int rowsAffected = await _context.SaveChangesAsync(cancellationToken);
        return rowsAffected;
    }

    public async Task<bool> UnitNameExistsAsync(string unitName, int? excludeUnitId = null, CancellationToken cancellationToken = default)
    {
        bool exists = await _context.Units.AnyAsync(
            u => u.UnitName == unitName && (excludeUnitId == null || u.UnitId != excludeUnitId),
            cancellationToken);
        return exists;
    }

    public async Task<bool> ActiveUnitExistsAsync(int unitId, CancellationToken cancellationToken = default)
    {
        bool exists = await _context.Units.AnyAsync(u => u.UnitId == unitId && u.IsActive, cancellationToken);
        return exists;
    }

    public async Task<bool> IsUnitInUseAsync(int unitId, CancellationToken cancellationToken = default)
    {
        bool usedByEmployees = await _context.Employees.AnyAsync(e => e.UnitId == unitId, cancellationToken);
        if (usedByEmployees)
        {
            return true;
        }

        bool usedByUsers = await _context.Users.AnyAsync(u => u.UnitId == unitId, cancellationToken);
        return usedByUsers;
    }
}
