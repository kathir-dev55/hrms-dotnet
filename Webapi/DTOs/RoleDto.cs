namespace WebApi.DTOs;

/// <summary>Outbound shape for a role.</summary>
public class RoleDto
{
    public int RoleId { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
