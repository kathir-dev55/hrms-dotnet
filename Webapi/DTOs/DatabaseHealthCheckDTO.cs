namespace WebApi.DTOs
{
    public class DatabaseHealthCheckDTO
    {
        public string Status { get; init; } = string.Empty;
        public bool Databasereachable { get; init; }
        public DateTime DateTimeUtc { get; init; } = DateTime.UtcNow;
    }
}
