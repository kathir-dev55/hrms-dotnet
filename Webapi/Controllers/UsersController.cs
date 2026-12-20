using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;
using WebApi.Validators;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IValidator<CreateUserDto> _createValidator;
    private readonly IValidator<UpdateUserDto> _updateValidator;
    private readonly IValidator<ChangePasswordDto> _changePasswordValidator;

    public UsersController(
        IUserService userService,
        IValidator<CreateUserDto> createValidator,
        IValidator<UpdateUserDto> updateValidator,
        IValidator<ChangePasswordDto> changePasswordValidator)
    {
        _userService = userService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _changePasswordValidator = changePasswordValidator;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<UserDto>>> Create(CreateUserDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToErrorResponse());
        }

        var user = await _userService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { userId = user.UserId },
            ApiResponse<UserDto>.SuccessResponse(user, "User created successfully."));
    }

    [HttpGet("{userId:int}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(int userId, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(userId, cancellationToken);
        return Ok(ApiResponse<UserDto>.SuccessResponse(user));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _userService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<UserDto>>.SuccessResponse(users));
    }

    [HttpPut("{userId:int}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update(int userId, UpdateUserDto dto, CancellationToken cancellationToken)
    {
        var validationContext = new ValidationContext<UpdateUserDto>(dto);
        validationContext.RootContextData[UpdateUserDtoValidator.UserIdContextKey] = userId;

        var validationResult = await _updateValidator.ValidateAsync(validationContext, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToErrorResponse());
        }

        var user = await _userService.UpdateAsync(userId, dto, cancellationToken);
        return Ok(ApiResponse<UserDto>.SuccessResponse(user, "User updated successfully."));
    }

    /// <summary>Soft-deletes the user (sets IsActive = false) rather than removing the row.</summary>
    [HttpDelete("{userId:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Deactivate(int userId, CancellationToken cancellationToken)
    {
        await _userService.DeactivateAsync(userId, cancellationToken);
        return Ok(ApiResponse<object>.SuccessResponse(new { }, "User deactivated successfully."));
    }

    [HttpPost("{userId:int}/change-password")]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword(int userId, ChangePasswordDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _changePasswordValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToErrorResponse());
        }

        await _userService.ChangePasswordAsync(userId, dto, cancellationToken);
        return Ok(ApiResponse<object>.SuccessResponse(new { }, "Password changed successfully."));
    }
}
