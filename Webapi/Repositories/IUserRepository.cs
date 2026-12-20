using WebApi.Models;

namespace WebApi.Repositories;

/// <summary>
/// Data access contract for User. Not based on IGenericRepository&lt;T&gt;
/// because User does not inherit BaseEntity (see Models/User.cs) and needs
/// lookups (by username, uniqueness checks) a generic repository can't express.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Update(User user);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<bool> UsernameExistsAsync(string username, int? excludeUserId = null, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, int? excludeUserId = null, CancellationToken cancellationToken = default);
}
