namespace WebApi.Models;

/// <summary>
/// Maps to the Users table. Deliberately does not inherit BaseEntity: the
/// business requirement is a literal UserId/CreatedDate shape rather than
/// the generic Id/CreatedAtUtc/IsDeleted audit columns used elsewhere.
/// </summary>
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public int UnitId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public Role Role { get; set; } = null!;
}   
