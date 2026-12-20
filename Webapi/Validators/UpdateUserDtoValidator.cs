using FluentValidation;
using WebApi.DTOs;
using WebApi.Repositories;

namespace WebApi.Validators;

/// <summary>
/// The controller passes the route userId in via ValidationContext.RootContextData["UserId"]
/// so uniqueness checks can exclude the user's own current row.
/// </summary>
public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
    public const string UserIdContextKey = "UserId";

    public UpdateUserDtoValidator(IUserRepository userRepository)
    {
        RuleFor(x => x.Username)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Username is required.")
            .Length(3, 100).WithMessage("Username must be between 3 and 100 characters.")
            .Matches("^[a-zA-Z0-9_.-]+$").WithMessage("Username may only contain letters, digits, underscore, dot and hyphen.")
            .MustAsync(async (_, username, context, ct) =>
                !await userRepository.UsernameExistsAsync(username, GetCurrentUserId(context), ct))
            .WithMessage("Username is already taken.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not a valid email address.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.")
            .MustAsync(async (_, email, context, ct) =>
                !await userRepository.EmailExistsAsync(email, GetCurrentUserId(context), ct))
            .WithMessage("Email is already registered.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(200).WithMessage("Full name must not exceed 200 characters.");

        RuleFor(x => x.RoleId)
            .GreaterThan(0).WithMessage("RoleId must be a valid positive identifier.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("UnitId must be a valid positive identifier.");
    }

    private static int? GetCurrentUserId(ValidationContext<UpdateUserDto> context) =>
        context.RootContextData.TryGetValue(UserIdContextKey, out var value) && value is int userId
            ? userId
            : null;
}
