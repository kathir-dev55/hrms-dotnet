using WebApi.DTOs;
namespace WebApi.Services
{
    public interface IDatabaseHealthCheckService
    {
         Task<DatabaseHealthCheckDTO> CheckAsync(CancellationToken cancellationToken = default);
    }
}
