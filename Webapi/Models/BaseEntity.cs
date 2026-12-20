namespace WebApi.Models;

/// <summary>
/// Common columns every persisted entity should have. Concrete business
/// entities (added later, outside this scaffold) should inherit from this.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
}
