using WebApi.DTOs;

namespace WebApi.Services;

/// <summary>
/// Sample service demonstrating the Controller -> Service -> Repository/DbContext
/// flow without introducing a business domain. Safe to delete once real
/// business services are added, or keep as the app's readiness probe.
/// </summary>
public interface IHealthService
{
    Task<HealthCheckResponse> CheckAsync(CancellationToken cancellationToken = default);
}
