namespace WebApi.Models;

/// <summary>
/// Maps to the Units table — an organizational/business unit such as
/// "Chennai Unit". Deliberately does not inherit BaseEntity, same reasoning
/// as Employee and Role: the table is a literal UnitId/CreatedDate/IsActive
/// shape, not BaseEntity's generic audit-column shape.
/// </summary>
public class Unit
{
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }

    /// <summary>Collection navigation: all Employees currently assigned to this Unit.</summary>
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
