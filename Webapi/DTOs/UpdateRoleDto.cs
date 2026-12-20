namespace WebApi.DTOs;

/// <summary>Inbound shape for editing a role. RoleId comes from the route, not the body.</summary>
public class UpdateRoleDto
{
    public string RoleName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
