using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApi.Models;

namespace WebApi.Configurations.EntityConfigurations;

/// <summary>
/// Fluent API mapping for Role, picked up automatically by
/// ApplicationDbContext.OnModelCreating via ApplyConfigurationsFromAssembly.
/// </summary>
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.RoleId);

        builder.Property(r => r.RoleName)
            .IsRequired()
            .HasMaxLength(100);
        builder.HasIndex(r => r.RoleName).IsUnique();

        builder.Property(r => r.Description)
            .HasMaxLength(500);
    }
}
