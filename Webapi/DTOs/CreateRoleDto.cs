namespace WebApi.DTOs;

/// <summary>Inbound shape for creating a role.</summary>
public class CreateRoleDto
{
    public string RoleName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
