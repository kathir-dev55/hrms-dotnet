

using WebApi.Data;
using WebApi.DTOs;

namespace WebApi.Services
{
    public class DatabaseHealthCheckService: IDatabaseHealthCheckService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseHealthCheckService> _logger;

        public DatabaseHealthCheckService(ApplicationDbContext context,ILogger<DatabaseHealthCheckService> logger) { 
            _context = context;
            _logger = logger;

        }


        public async Task<DatabaseHealthCheckDTO> CheckAsync(CancellationToken cancellationToken)
        {

            var canConnect = await _context.Database.CanConnectAsync(cancellationToken);


            if (!canConnect)
            {
                _logger.LogWarning("Database Connectiviy Issue Please Check the Connection");

            }

            return new DatabaseHealthCheckDTO
            {
                Status = canConnect ? "Healthy" : "Unhealthy",
                Databasereachable = canConnect

            };


        }
    }
}
