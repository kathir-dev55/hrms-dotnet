using FluentValidation;
using WebApi.DTOs;
using WebApi.Repositories;

namespace WebApi.Validators;

/// <summary>
/// The controller passes the route roleId in via ValidationContext.RootContextData["RoleId"]
/// so the uniqueness check can exclude the role's own current row.
/// </summary>
public class UpdateRoleDtoValidator : AbstractValidator<UpdateRoleDto>
{
    public const string RoleIdContextKey = "RoleId";

    public UpdateRoleDtoValidator(IRoleRepository roleRepository)
    {
        RuleFor(x => x.RoleName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Role name is required.")
            .Length(2, 100).WithMessage("Role name must be between 2 and 100 characters.")
            .MustAsync(async (dto, roleName, context, cancellationToken) =>
            {
                int? currentRoleId = GetCurrentRoleId(context);
                bool exists = await roleRepository.RoleNameExistsAsync(roleName, currentRoleId, cancellationToken);
                return !exists;
            })
            .WithMessage("Role name already exists.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }

    private static int? GetCurrentRoleId(ValidationContext<UpdateRoleDto> context)
    {
        if (context.RootContextData.TryGetValue(RoleIdContextKey, out object? value) && value is int roleId)
        {
            return roleId;
        }

        return null;
    }
}
