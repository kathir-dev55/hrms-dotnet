using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApi.Models;

namespace WebApi.Configurations.EntityConfigurations;

/// <summary>
/// Fluent API mapping for Employee, picked up automatically by
/// ApplicationDbContext.OnModelCreating via ApplyConfigurationsFromAssembly.
/// </summary>
public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.EmployeeId);

        builder.Property(e => e.EmployeeCode)
            .IsRequired()
            .HasMaxLength(20);
        builder.HasIndex(e => e.EmployeeCode).IsUnique();

        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);
        builder.HasIndex(e => e.Email).IsUnique();

        builder.Property(e => e.Mobile)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.Gender)
            .HasMaxLength(10);

        builder.Property(e => e.DateOfBirth)
            .HasColumnType("date");

        builder.Property(e => e.DateOfJoining)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(e => e.Designation)
            .HasMaxLength(100);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedDate)
            .IsRequired();

        // Restrict (not Cascade): deleting a Unit must never silently delete
        // its Employees. MySQL rejects the delete while any Employee still
        // references the Unit; UnitService checks first to return a clear 400.
        builder.HasOne(e => e.Unit)
            .WithMany(u => u.Employees)
            .HasForeignKey(e => e.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}