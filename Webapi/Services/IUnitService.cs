using WebApi.DTOs;

namespace WebApi.Services;

public interface IUnitService
{
    Task<UnitDto> CreateAsync(CreateUnitDto dto, CancellationToken cancellationToken = default);

    /// <summary>Throws KeyNotFoundException if no unit with the given id exists.</summary>
    Task<UnitDto> GetByIdAsync(int unitId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Throws KeyNotFoundException if no unit with the given id exists.</summary>
    Task<UnitDto> UpdateAsync(int unitId, UpdateUnitDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Throws KeyNotFoundException if the unit doesn't exist, or
    /// ArgumentException if the unit is still assigned to at least one
    /// employee or user (deactivate it via UpdateAsync instead).
    /// </summary>
    Task DeleteAsync(int unitId, CancellationToken cancellationToken = default);
}
