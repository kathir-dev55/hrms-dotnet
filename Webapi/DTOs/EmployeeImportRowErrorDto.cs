namespace WebApi.DTOs;

/// <summary>One row from an import file that failed, and why.</summary>
public class EmployeeImportRowErrorDto
{
    public int RowNumber { get; init; }
    public string Reason { get; init; } = string.Empty;
}
