using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetMaxEmployeeIdAsync(CancellationToken cancellationToken = default)
    {
        bool hasAnyEmployees = await _context.Employees.AnyAsync(cancellationToken);
        if (!hasAnyEmployees)
        {
            return 0;
        }

        int maxEmployeeId = await _context.Employees.MaxAsync(e => e.EmployeeId, cancellationToken);
        return maxEmployeeId;
    }

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(employee, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int rowsAffected = await _context.SaveChangesAsync(cancellationToken);
        return rowsAffected;
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        bool exists = await _context.Employees.AnyAsync(e => e.Email == email, cancellationToken);
        return exists;
    }

    public async Task<(IReadOnlyList<Employee> Employees, int TotalCount)> GetPagedAsync(string? search, string? designation, bool? isActive, int? unitId, string? sortBy, bool isDescending, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        // Only a query description at this point — no SQL has been sent yet.
        IQueryable<Employee> query = _context.Employees;

        // Adds a WHERE clause to the description; MySQL does the actual matching.
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(e =>
                e.EmployeeCode.Contains(search) ||
                e.FirstName.Contains(search) ||
                e.LastName.Contains(search) ||
                e.Email.Contains(search) ||
                e.Mobile.Contains(search));
        }


        // Each extra Where() is ANDed with the ones before it.
        if (!string.IsNullOrEmpty(designation))
        {
            query = query.Where(e => e.Designation == designation);
        }

        if (isActive.HasValue)
        {
            query = query.Where(e => e.IsActive == isActive.Value);
        }

        if (unitId.HasValue)
        {
            query = query.Where(e => e.UnitId == unitId.Value);
        }

        // Both queries below start from the same filtered query, so TotalCount
        // counts the matching rows, not the whole table.
        int totalCount = await query.CountAsync(cancellationToken);

        int recordsToSkip = (pageNumber - 1) * pageSize;

        // ORDER BY must come before Skip/Take, otherwise "page 1" has no defined meaning.
        // Include() adds a JOIN to Units so MapToDto can read employee.Unit.UnitName.
        // Only on the page query — the count doesn't need unit data.
        List<Employee> employees = await ApplySorting(query, sortBy, isDescending)
            .Include(e => e.Unit)
            .Skip(recordsToSkip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (employees, totalCount);
    }

    /// <summary>
    /// Whitelist of sortable columns. sortBy is only compared against known
    /// names — it never becomes part of the SQL — and anything unknown falls
    /// back to EmployeeId. sortBy is expected lower-case (the service does that).
    /// </summary>
    private static IOrderedQueryable<Employee> ApplySorting(IQueryable<Employee> query, string? sortBy, bool isDescending)
    {
        IOrderedQueryable<Employee> orderedQuery;

        switch (sortBy)
        {
            case "employeecode":
                orderedQuery = isDescending
                    ? query.OrderByDescending(e => e.EmployeeCode)
                    : query.OrderBy(e => e.EmployeeCode);
                break;

            case "employeename":
                orderedQuery = isDescending
                    ? query.OrderByDescending(e => e.FirstName).ThenByDescending(e => e.LastName)
                    : query.OrderBy(e => e.FirstName).ThenBy(e => e.LastName);
                break;

            case "dateofjoining":
                orderedQuery = isDescending
                    ? query.OrderByDescending(e => e.DateOfJoining)
                    : query.OrderBy(e => e.DateOfJoining);
                break;

            default:
                // EmployeeId is unique, so no tie-breaker is needed here.
                return isDescending
                    ? query.OrderByDescending(e => e.EmployeeId)
                    : query.OrderBy(e => e.EmployeeId);
        }

        // Tie-breaker: many employees can share a name or joining date, and
        // without a unique last column the same row could show on two pages.
        return orderedQuery.ThenBy(e => e.EmployeeId);
    }

}
