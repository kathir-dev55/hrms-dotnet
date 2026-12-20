using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

/// <summary>
/// EF Core session against MySQL. Add DbSet properties here once business
/// entities are introduced; entity Fluent API configuration lives in
/// Configurations/EntityConfigurations and is picked up automatically.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Unit> Units => Set<Unit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override int SaveChanges()
    {
        ApplyAuditTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditTimestamps()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
            }
        }
    }
}

// Entity
//    = What data do I have?

// Configuration
//    = What database rules should it have?

// DbContext
//    = EF Core's connection/model gateway

// ApplyConfigurationsFromAssembly
//    = Find and apply my configuration classes

// Migration
//    = Generate database changes

// Database Update
//    = Actually apply those changes to SQL Server
