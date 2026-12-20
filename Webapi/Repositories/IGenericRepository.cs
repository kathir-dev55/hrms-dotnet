using System.Linq.Expressions;
using WebApi.Models;

namespace WebApi.Repositories;

/// <summary>
/// Generic CRUD contract shared by every entity repository. Business
/// modules add entity-specific repositories that inherit from
/// IGenericRepository&lt;TEntity&gt; when domain-specific queries are needed.
/// </summary>
public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
