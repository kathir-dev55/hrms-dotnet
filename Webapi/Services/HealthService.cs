using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTOs;

namespace WebApi.Services;

public class HealthService : IHealthService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HealthService> _logger;

    public HealthService(ApplicationDbContext context, ILogger<HealthService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<HealthCheckResponse> CheckAsync(CancellationToken cancellationToken = default)
    {
        var canConnect = await _context.Database.CanConnectAsync(cancellationToken);

        if (!canConnect)
        {
            _logger.LogWarning("Database connectivity check failed");
        }

        return new HealthCheckResponse
        {
            Status = canConnect ? "Healthy" : "Degraded",
            DatabaseReachable = canConnect
        };
    }
}
