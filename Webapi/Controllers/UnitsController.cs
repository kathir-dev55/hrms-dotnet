using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Authorization;
using WebApi.DTOs;
using WebApi.Services;
using WebApi.Validators;

namespace WebApi.Controllers;

/// <summary>
/// Class-level [Authorize] lets any authenticated user read units (the
/// Employee screen's Unit dropdown needs them), same approach as
/// EmployeesController. Changing unit master data additionally requires
/// the AdminOnly policy, layered on with a method-level [Authorize].
/// </summary>
[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class UnitsController : ControllerBase
{
    private readonly IUnitService _unitService;
    private readonly IValidator<CreateUnitDto> _createValidator;
    private readonly IValidator<UpdateUnitDto> _updateValidator;

    public UnitsController(
        IUnitService unitService,
        IValidator<CreateUnitDto> createValidator,
        IValidator<UpdateUnitDto> updateValidator)
    {
        _unitService = unitService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpPost]
    //[Authorize(Policy = PolicyNames.AdminOnly)]
    public async Task<ActionResult<ApiResponse<UnitDto>>> Create(CreateUnitDto dto, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
           return BadRequest(validationResult.ToErrorResponse());  
        }

        UnitDto unit = await _unitService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { unitId = unit.UnitId },
            ApiResponse<UnitDto>.SuccessResponse(unit, "Unit created successfully."));
    }

    [HttpGet("{unitId:int}")]
    public async Task<ActionResult<ApiResponse<UnitDto>>> GetById(int unitId, CancellationToken cancellationToken)
    {
        UnitDto unit = await _unitService.GetByIdAsync(unitId, cancellationToken);
        return Ok(ApiResponse<UnitDto>.SuccessResponse(unit));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UnitDto>>>> GetAll(CancellationToken cancellationToken)
    {
        IReadOnlyList<UnitDto> units = await _unitService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<UnitDto>>.SuccessResponse(units));
    }

    [HttpPut("{unitId:int}")]
    [Authorize(Policy = PolicyNames.AdminOnly)]
    public async Task<ActionResult<ApiResponse<UnitDto>>> Update(int unitId, UpdateUnitDto dto, CancellationToken cancellationToken)
    {
        ValidationContext<UpdateUnitDto> validationContext = new ValidationContext<UpdateUnitDto>(dto);
        validationContext.RootContextData[UpdateUnitDtoValidator.UnitIdContextKey] = unitId;

        ValidationResult validationResult = await _updateValidator.ValidateAsync(validationContext, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToErrorResponse());
        }

        UnitDto unit = await _unitService.UpdateAsync(unitId, dto, cancellationToken);
        return Ok(ApiResponse<UnitDto>.SuccessResponse(unit, "Unit updated successfully."));
    }

    [HttpDelete("{unitId:int}")]
    [Authorize(Policy = PolicyNames.AdminOnly)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int unitId, CancellationToken cancellationToken)
    {
        await _unitService.DeleteAsync(unitId, cancellationToken);
        return Ok(ApiResponse<object>.SuccessResponse(new { }, "Unit deleted successfully."));
    }
}
