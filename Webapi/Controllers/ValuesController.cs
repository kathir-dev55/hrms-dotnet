using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {

        private readonly IUserService _userService;

        private readonly IValidator<CreateUserDto> _createValidator;

        private readonly IValidator<UpdateUserDto> _updateValidator;
        private readonly IValidator<ChangePasswordDto> _changePasswordValidator;


        public ValuesController(IUserService userService, IValidator<CreateUserDto> createValidator, IValidator<UpdateUserDto> updateValidator, IValidator<ChangePasswordDto> changePasswordValidator)
        {
            _userService = userService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _changePasswordValidator = changePasswordValidator;
        }


        [HttpGet("{UserId:int}")]

        public async Task<ActionResult<ApiResponse<UserDto>>> GetById(int id, CancellationToken cancellationToken = default)
        {
            var user = await _userService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<UserDto>.SuccessResponse(user))   ;
        }


    }
}
