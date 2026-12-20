using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseHealthCheckController : ControllerBase
    {
        private readonly IDatabaseHealthCheckService _databaseHealthCheckService;


        public DatabaseHealthCheckController(IDatabaseHealthCheckService databaseHealthCheckService) {

            _databaseHealthCheckService = databaseHealthCheckService;
        }
        [HttpGet]
        public async Task<ActionResult<ApiResponse< DatabaseHealthCheckDTO>>> Get(CancellationToken cancellationToken)
        {

            var result = await _databaseHealthCheckService.CheckAsync(cancellationToken);

            return Ok(ApiResponse<DatabaseHealthCheckDTO>.SuccessResponse(result));


        }
    }
}
