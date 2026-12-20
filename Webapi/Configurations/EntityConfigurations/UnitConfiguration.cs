using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApi.Models;

namespace WebApi.Configurations.EntityConfigurations;

/// <summary>
/// Fluent API mapping for Unit, picked up automatically by
/// ApplicationDbContext.OnModelCreating via ApplyConfigurationsFromAssembly.
/// The Unit → Employees relationship is configured on the dependent side,
/// in EmployeeConfiguration (same as Role → Users lives in UserConfiguration).
/// </summary>
public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");

        builder.HasKey(u => u.UnitId);

        builder.Property(u => u.UnitName)
            .IsRequired()
            .HasMaxLength(100);
        builder.HasIndex(u => u.UnitName).IsUnique();

        builder.Property(u => u.Description)
            .HasMaxLength(500);

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.CreatedDate)
            .IsRequired();
    }
}

