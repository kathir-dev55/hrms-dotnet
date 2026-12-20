namespace WebApi.DTOs;

/// <summary>Outbound shape for an employee.</summary>
public class EmployeeDto
{
    public int EmployeeId { get; init; }
    public string EmployeeCode { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Mobile { get; init; } = string.Empty;
    public string? Gender { get; init; }
    public DateTime? DateOfBirth { get; init; }
    public DateTime DateOfJoining { get; init; }
    public string? Designation { get; init; }
    public int UnitId { get; init; }
    public string UnitName { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
}
