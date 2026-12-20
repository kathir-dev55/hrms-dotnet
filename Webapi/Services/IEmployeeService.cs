using WebApi.DTOs;

namespace WebApi.Services;

public interface IEmployeeService
{
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads an Excel file row by row, validates and inserts each valid
    /// row immediately, and skips (without stopping) any row that fails.
    /// Returns a summary of what succeeded and what didn't.
    /// </summary>
    Task<EmployeeImportResultDto> ImportAsync(Stream fileStream, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds a blank .xlsx workbook with the header row (and one example
    /// row) matching the column order ImportAsync expects. Pure in-memory
    /// work, no database access, so this is synchronous, not async.
    /// </summary>
    byte[] GenerateImportTemplate();

    /// <summary>
    /// Returns one page of employees, optionally filtered by a search term,
    /// designation and active status. pageNumber/pageSize are clamped to
    /// sane bounds here (never trusted as-is from the caller); a null/blank
    /// search or designation, or a null isActive/unitId, means "no filter".
    /// sortBy: EmployeeCode, EmployeeName or DateOfJoining (case-insensitive,
    /// anything else → EmployeeId); sortOrder: "desc", otherwise ascending.
    /// </summary>
    Task<PagedResult<EmployeeDto>> GetPagedAsync(string? search, string? designation, bool? isActive, int? unitId, string? sortBy, string? sortOrder, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
