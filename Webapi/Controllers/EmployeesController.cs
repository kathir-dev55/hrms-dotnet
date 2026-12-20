using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Authorization;
using WebApi.DTOs;
using WebApi.Services;
using WebApi.Validators;

namespace WebApi.Controllers;

/// <summary>
/// Class-level [Authorize] requires any authenticated user for every action
/// (keeps GetAll available to all logged-in users, same as UsersController).
/// Actions that create data or hand out the import template additionally
/// require the AdminOnly policy, layered on with a method-level [Authorize].
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IValidator<CreateEmployeeDto> _createValidator;

    public EmployeesController(IEmployeeService employeeService, IValidator<CreateEmployeeDto> createValidator)
    {
        _employeeService = employeeService;
        _createValidator = createValidator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<EmployeeDto>>>> GetAll(string? search = null, string? designation = null, bool? isActive = null, int? unitId = null, string? sortBy = null, string? sortOrder = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var pagedResult = await _employeeService.GetPagedAsync(search, designation, isActive, unitId, sortBy, sortOrder, pageNumber, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResult<EmployeeDto>>.SuccessResponse(pagedResult));
    }

    [HttpPost]
    //[Authorize(Policy = PolicyNames.AdminOnly)]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create(CreateEmployeeDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToErrorResponse());
        }

        var employee = await _employeeService.CreateAsync(dto, cancellationToken);
        return StatusCode(201, ApiResponse<EmployeeDto>.SuccessResponse(employee, "Employee created successfully."));
    }

    [HttpPost("import")]
    [Authorize(Policy = PolicyNames.AdminOnly)]
    public async Task<ActionResult<ApiResponse<EmployeeImportResultDto>>> Import(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(ApiResponse<object>.FailureResponse("Please upload a non-empty Excel (.xlsx) file."));
        }

        using (Stream fileStream = file.OpenReadStream())
        {
            var result = await _employeeService.ImportAsync(fileStream, cancellationToken);
            return Ok(ApiResponse<EmployeeImportResultDto>.SuccessResponse(result, "Employee import completed."));
        }
    }

    [HttpGet("import-template")]
    [Authorize(Policy = PolicyNames.AdminOnly)]
    public IActionResult DownloadImportTemplate()
    {
        byte[] fileContent = _employeeService.GenerateImportTemplate();
        string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        string fileName = "EmployeeImportTemplate.xlsx";
        return File(fileContent, contentType, fileName);
    }
}
