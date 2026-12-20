namespace WebApi.DTOs;

/// <summary>Outbound shape for a unit.</summary>
public class UnitDto
{
    public int UnitId { get; init; }
    public string UnitName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
}
