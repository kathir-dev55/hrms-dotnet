using WebApi.Models;

namespace WebApi.Repositories;

/// <summary>
/// Data access contract for Unit. Not based on IGenericRepository&lt;T&gt;
/// because Unit does not inherit BaseEntity (see Models/Unit.cs), same
/// reasoning as IRoleRepository and IEmployeeRepository.
/// </summary>
public interface IUnitRepository
{
    Task<Unit?> GetByIdAsync(int unitId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Unit>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Unit unit, CancellationToken cancellationToken = default);
    void Update(Unit unit);
    void Remove(Unit unit);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<bool> UnitNameExistsAsync(string unitName, int? excludeUnitId = null, CancellationToken cancellationToken = default);

    /// <summary>True if a unit with this id exists and is active — the only kind an employee may be assigned to.</summary>
    Task<bool> ActiveUnitExistsAsync(int unitId, CancellationToken cancellationToken = default);

    /// <summary>
    /// True if at least one Employee or User row currently references this UnitId.
    /// Users.UnitId has no foreign key, so it is checked here explicitly.
    /// </summary>
    Task<bool> IsUnitInUseAsync(int unitId, CancellationToken cancellationToken = default);
}
