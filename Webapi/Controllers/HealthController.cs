using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;

namespace WebApi.Controllers;

/// <summary>
/// Infrastructure endpoint (not a business module) that exercises the full
/// Controller -> Service -> DbContext -> MySQL pipeline end to end so the
/// scaffold can be verified before any real feature is built on top of it.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IHealthService _healthService;

    public HealthController(IHealthService healthService)
    {
        _healthService = healthService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<HealthCheckResponse>>> Get(CancellationToken cancellationToken)
    {
        var result = await _healthService.CheckAsync(cancellationToken);
        return Ok(ApiResponse<HealthCheckResponse>.SuccessResponse(result));
    }
}
