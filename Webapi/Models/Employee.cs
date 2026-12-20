namespace WebApi.Models;

/// <summary>
/// Maps to the Employees table. Deliberately does not inherit BaseEntity,
/// same reasoning as User and Role: the business requirement is a literal
/// EmployeeId/CreatedDate/IsActive shape, not BaseEntity's generic
/// Id/CreatedAtUtc/IsDeleted columns.
/// </summary>
public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime DateOfJoining { get; set; }
    public string? Designation { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }

    public int UnitId { get; set; }

    /// <summary>Reference navigation to the owning Unit. The "null!" tells the compiler EF Core will populate this, since UnitId is a required FK.</summary>
    public Unit Unit { get; set; } = null!;
}
