namespace WebApi.DTOs
{
    public class UpdateEmployeeDto
    {
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Mobile { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public DateTime? DateOfBirth { get; init; }
        public DateTime DateOfJoining { get; init; }
        public string? Designation { get; init; }
    }
}
