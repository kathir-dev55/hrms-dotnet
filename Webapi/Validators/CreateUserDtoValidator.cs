using FluentValidation;
using WebApi.DTOs;
using WebApi.Repositories;

namespace WebApi.Validators;

public class CreateUserDtoValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserDtoValidator(IUserRepository userRepository)
    {
        RuleFor(x => x.Username)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Username is required.")
            .Length(3, 100).WithMessage("Username must be between 3 and 100 characters.")
            .Matches("^[a-zA-Z0-9_.-]+$").WithMessage("Username may only contain letters, digits, underscore, dot and hyphen.")
            .MustAsync(async (username, ct) => !await userRepository.UsernameExistsAsync(username, cancellationToken: ct))
            .WithMessage("Username is already taken.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not a valid email address.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.")
            .MustAsync(async (email, ct) => !await userRepository.EmailExistsAsync(email, cancellationToken: ct))
            .WithMessage("Email is already registered.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(200).WithMessage("Full name must not exceed 200 characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

        RuleFor(x => x.RoleId)
            .GreaterThan(0).WithMessage("RoleId must be a valid positive identifier.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("UnitId must be a valid positive identifier.");
    }
}
