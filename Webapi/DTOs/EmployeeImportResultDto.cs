namespace WebApi.DTOs;

/// <summary>Summary returned after a bulk Employee import finishes.</summary>
public class EmployeeImportResultDto
{
    public int TotalRows { get; init; }
    public int SuccessCount { get; init; }
    public int FailedCount { get; init; }
    public IReadOnlyList<EmployeeImportRowErrorDto> Errors { get; init; } = new List<EmployeeImportRowErrorDto>();
}
