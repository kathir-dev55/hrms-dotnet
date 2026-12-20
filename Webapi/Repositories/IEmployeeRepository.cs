using WebApi.Models;

namespace WebApi.Repositories;

/// <summary>
/// Data access contract for Employee. Not based on IGenericRepository&lt;T&gt;
/// because Employee does not inherit BaseEntity (see Models/Employee.cs),
/// same reasoning as IUserRepository and IRoleRepository. Only what Single
/// Employee Creation needs is here for now — more methods will be added
/// alongside future phases (GetById, list, update, and so on).
/// </summary>
public interface IEmployeeRepository
{
    /// <summary>Highest EmployeeId currently in the table, or 0 if the table is empty. Used to generate the next EmployeeCode.</summary>
    Task<int> GetMaxEmployeeIdAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns one page of Employees together with
    /// the total count of matching rows — not just this page. search is
    /// matched against EmployeeCode, FirstName, LastName, Email and Mobile;
    /// designation, isActive and unitId are exact matches. Any null parameter adds
    /// no condition at all (it means "All", not "IS NULL"). sortBy is one of
    /// "employeecode", "employeename", "dateofjoining" (lower-case); anything
    /// else, including null, sorts by EmployeeId.
    /// </summary>
    Task<(IReadOnlyList<Employee> Employees, int TotalCount)> GetPagedAsync(string? search, string? designation, bool? isActive, int? unitId, string? sortBy, bool isDescending, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
