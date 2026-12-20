namespace WebApi.DTOs;

/// <summary>
/// Inbound shape for editing a unit. UnitId comes from the route, not the
/// body. Setting IsActive = false is how a unit that still has employees
/// is retired (it can't be deleted while in use).
/// </summary>
public class UpdateUnitDto
{
    public string UnitName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public bool IsActive { get; init; } = true;
}
