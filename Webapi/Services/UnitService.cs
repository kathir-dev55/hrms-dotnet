using WebApi.DTOs;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Services;

public class UnitService : IUnitService
{
    private readonly IUnitRepository _unitRepository;
    private readonly ILogger<UnitService> _logger;

    public UnitService(IUnitRepository unitRepository, ILogger<UnitService> logger)
    {
        _unitRepository = unitRepository;
        _logger = logger;
    }

    public async Task<UnitDto> CreateAsync(CreateUnitDto dto, CancellationToken cancellationToken = default)
    {
        Unit unit = new Unit();
        unit.UnitName = dto.UnitName;
        unit.Description = dto.Description;
        unit.IsActive = true;
        unit.CreatedDate = DateTime.UtcNow;

        await _unitRepository.AddAsync(unit, cancellationToken);
        await _unitRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created unit {UnitId} ({UnitName})", unit.UnitId, unit.UnitName);
        return MapToDto(unit);
    }
    public async Task<UnitDto> GetByIdAsync(int unitId, CancellationToken cancellationToken = default)
    {
        Unit? unit = await _unitRepository.GetByIdAsync(unitId, cancellationToken);
        if (unit == null)
        {
            throw new KeyNotFoundException("Unit " + unitId + " was not found.");
        }

        return MapToDto(unit);
    }

    public async Task<IReadOnlyList<UnitDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Unit> units = await _unitRepository.GetAllAsync(cancellationToken);

        List<UnitDto> unitDtos = new List<UnitDto>();
        foreach (Unit unit in units)
        {
            unitDtos.Add(MapToDto(unit));
        }

        return unitDtos;
    }

    public async Task<UnitDto> UpdateAsync(int unitId, UpdateUnitDto dto, CancellationToken cancellationToken = default)
    {
        Unit? unit = await _unitRepository.GetByIdAsync(unitId, cancellationToken);
        if (unit == null)
        {
            throw new KeyNotFoundException("Unit " + unitId + " was not found.");
        }

        unit.UnitName = dto.UnitName;
        unit.Description = dto.Description;
        unit.IsActive = dto.IsActive;
        unit.UpdatedDate = DateTime.UtcNow;

        _unitRepository.Update(unit);
        await _unitRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated unit {UnitId}", unitId);
        return MapToDto(unit);
    }

    public async Task DeleteAsync(int unitId, CancellationToken cancellationToken = default)
    {
        Unit? unit = await _unitRepository.GetByIdAsync(unitId, cancellationToken);
        if (unit == null)
        {
            throw new KeyNotFoundException("Unit " + unitId + " was not found.");
        }

        // Checked here (not left to the FK) so the caller gets a clear 400
        // instead of a raw MySQL foreign-key error surfacing as a 500.
        bool isInUse = await _unitRepository.IsUnitInUseAsync(unitId, cancellationToken);
        if (isInUse)
        {
            throw new ArgumentException("Cannot delete unit " + unitId + " because it is still assigned to existing employees or users. Deactivate it instead.");
        }

        _unitRepository.Remove(unit);
        await _unitRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted unit {UnitId}", unitId);
    }

    private static UnitDto MapToDto(Unit unit)
    {
        UnitDto dto = new UnitDto
        {
            UnitId = unit.UnitId,
            UnitName = unit.UnitName,
            Description = unit.Description,
            IsActive = unit.IsActive,
            CreatedDate = unit.CreatedDate
        };

        return dto;
    }
}
