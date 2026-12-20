using WebApi.DTOs;

namespace WebApi.Services
{
    public interface IAuthKathirService
    {
        public Task<LoginResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken);
    }
}
