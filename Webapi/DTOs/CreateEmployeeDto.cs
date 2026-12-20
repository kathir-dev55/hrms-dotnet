namespace WebApi.DTOs;

/// <summary>
/// Inbound shape for creating an employee. Deliberately excludes
/// EmployeeCode (system-generated), IsActive and CreatedDate (both set by
/// the backend) — the frontend has no say over any of these.
/// </summary>
public class CreateEmployeeDto
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Mobile { get; init; } = string.Empty;
    public string? Gender { get; init; }
    public DateTime? DateOfBirth { get; init; }
    public DateTime DateOfJoining { get; init; }
    public string? Designation { get; init; }
    public int UnitId { get; init; }
}
