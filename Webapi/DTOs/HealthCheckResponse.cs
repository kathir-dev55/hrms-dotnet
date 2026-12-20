namespace WebApi.DTOs;

public class HealthCheckResponse
{
    public string Status { get; init; } = "Unknown";
    public bool DatabaseReachable { get; init; }
    public DateTime CheckedAtUtc { get; init; } = DateTime.UtcNow;
}
