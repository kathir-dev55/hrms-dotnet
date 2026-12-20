using FluentValidation;
using WebApi.DTOs;
using WebApi.Repositories;

namespace WebApi.Validators;

public class CreateEmployeeDtoValidator : AbstractValidator<CreateEmployeeDto>
{
    private static readonly string[] AllowedGenders = new string[] { "Male", "Female", "Other" };

    public CreateEmployeeDtoValidator(IEmployeeRepository employeeRepository, IUnitRepository unitRepository)
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not a valid email address.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.")
            .MustAsync(async (email, cancellationToken) =>
            {
                bool exists = await employeeRepository.EmailExistsAsync(email, cancellationToken);
                return !exists;
            })
            .WithMessage("Email is already registered.");

        RuleFor(x => x.Mobile)
            .NotEmpty().WithMessage("Mobile number is required.")
            .MaximumLength(20).WithMessage("Mobile number must not exceed 20 characters.");

        RuleFor(x => x.Gender)
            .Must(BeAnAllowedGender).WithMessage("Gender must be one of: Male, Female, Other.");

        RuleFor(x => x.DateOfJoining)
            .NotEmpty().WithMessage("Date of joining is required.");

        RuleFor(x => x.Designation)
            .MaximumLength(100).WithMessage("Designation must not exceed 100 characters.");

        RuleFor(x => x.UnitId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("Unit is required.")
            .MustAsync(async (unitId, cancellationToken) =>
            {
                bool exists = await unitRepository.ActiveUnitExistsAsync(unitId, cancellationToken);
                return exists;
            })
            .WithMessage("Unit does not exist or is inactive.");
    }

    private static bool BeAnAllowedGender(string? gender)
    {
        if (gender == null)
        {
            return true;
        }

        foreach (string allowedGender in AllowedGenders)
        {
            if (allowedGender == gender)
            {
                return true;
            }
        }

        return false;
    }
}
