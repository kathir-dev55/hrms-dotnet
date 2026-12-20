namespace WebApi.DTOs;

/// <summary>
/// Inbound shape for creating a unit. IsActive and CreatedDate are set by
/// the backend — a new unit always starts active.
/// </summary>
public class CreateUnitDto
{
    public string UnitName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
