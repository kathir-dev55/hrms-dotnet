using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;
using WebApi.Validators;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly IValidator<CreateRoleDto> _createValidator;
    private readonly IValidator<UpdateRoleDto> _updateValidator;

    public RolesController(
        IRoleService roleService,
        IValidator<CreateRoleDto> createValidator,
        IValidator<UpdateRoleDto> updateValidator)
    {
        _roleService = roleService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Create(CreateRoleDto dto, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToErrorResponse());
        }

        RoleDto role = await _roleService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { roleId = role.RoleId },
            ApiResponse<RoleDto>.SuccessResponse(role, "Role created successfully."));
    }

   

    [HttpGet("{roleId:int}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> GetById(int roleId, CancellationToken cancellationToken)
    {
        RoleDto role = await _roleService.GetByIdAsync(roleId, cancellationToken);
        return Ok(ApiResponse<RoleDto>.SuccessResponse(role));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<RoleDto>>>> GetAll(CancellationToken cancellationToken)
    {
        IReadOnlyList<RoleDto> roles = await _roleService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<RoleDto>>.SuccessResponse(roles));
    }

    [HttpPut("{roleId:int}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Update(int roleId, UpdateRoleDto dto, CancellationToken cancellationToken)
    {
        ValidationContext<UpdateRoleDto> validationContext = new ValidationContext<UpdateRoleDto>(dto);
        validationContext.RootContextData[UpdateRoleDtoValidator.RoleIdContextKey] = roleId;

        ValidationResult validationResult = await _updateValidator.ValidateAsync(validationContext, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToErrorResponse());
        }

        RoleDto role = await _roleService.UpdateAsync(roleId, dto, cancellationToken);
        return Ok(ApiResponse<RoleDto>.SuccessResponse(role, "Role updated successfully."));
    }

    [HttpDelete("{roleId:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int roleId, CancellationToken cancellationToken)
    {
        await _roleService.DeleteAsync(roleId, cancellationToken);
        return Ok(ApiResponse<object>.SuccessResponse(new { }, "Role deleted successfully."));
    }
}
