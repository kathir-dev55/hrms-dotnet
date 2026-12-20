using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;
    private readonly ILogger<RoleService> _logger;

    public RoleService(IRoleRepository roleRepository, ILogger<RoleService> logger)
    {
        _roleRepository = roleRepository;
        _logger = logger;
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto dto, CancellationToken cancellationToken = default)
    {
        Role role = new Role();
        role.RoleName = dto.RoleName;
        role.Description = dto.Description;

        await _roleRepository.AddAsync(role, cancellationToken);
        await _roleRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created role {RoleId} ({RoleName})", role.RoleId, role.RoleName);
        return MapToDto(role);
    }
    public async Task<RoleDto> GetByIdAsync(int roleId, CancellationToken cancellationToken = default)
    {
        Role? role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);
        if (role == null)
        {
            throw new KeyNotFoundException("Role " + roleId + " was not found.");
        }

        return MapToDto(role);
    }

    public async Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Role> roles = await _roleRepository.GetAllAsync(cancellationToken);

        List<RoleDto> roleDtos = new List<RoleDto>();
        foreach (Role role in roles)
        {
            roleDtos.Add(MapToDto(role));
        }

        return roleDtos;
    }

    public async Task<RoleDto> UpdateAsync(int roleId, UpdateRoleDto dto, CancellationToken cancellationToken = default)
    {
        Role? role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);
        if (role == null)
        {
            throw new KeyNotFoundException("Role " + roleId + " was not found.");
        }

        role.RoleName = dto.RoleName;
        role.Description = dto.Description;

        _roleRepository.Update(role);
        await _roleRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated role {RoleId}", roleId);
        return MapToDto(role);
    }

    public async Task DeleteAsync(int roleId, CancellationToken cancellationToken = default)
    {
        Role? role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);
        if (role == null)
        {
            throw new KeyNotFoundException("Role " + roleId + " was not found.");
        }

        bool isInUse = await _roleRepository.IsRoleInUseAsync(roleId, cancellationToken);
        if (isInUse)
        {
            throw new ArgumentException("Cannot delete role " + roleId + " because it is still assigned to existing users.");
        }

        _roleRepository.Remove(role);
        await _roleRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted role {RoleId}", roleId);
    }

    private static RoleDto MapToDto(Role role)
    {
        RoleDto dto = new RoleDto
        {
            RoleId = role.RoleId,
            RoleName = role.RoleName,
            Description = role.Description
        };

        return dto;
    }
}
