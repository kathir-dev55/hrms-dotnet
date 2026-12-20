using FluentValidation;
using WebApi.DTOs;
using WebApi.Repositories;

namespace WebApi.Validators;

public class CreateRoleDtoValidator : AbstractValidator<CreateRoleDto>
{
    public CreateRoleDtoValidator(IRoleRepository roleRepository)
    {
        RuleFor(x => x.RoleName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Role name is required.")
            .Length(2, 100).WithMessage("Role name must be between 2 and 100 characters.")
            .MustAsync(async (roleName, cancellationToken) =>
            {
                bool exists = await roleRepository.RoleNameExistsAsync(roleName, null, cancellationToken);
                return !exists;
            })
            .WithMessage("Role name already exists.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
