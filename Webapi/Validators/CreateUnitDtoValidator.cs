using FluentValidation;
using WebApi.DTOs;
using WebApi.Repositories;

namespace WebApi.Validators;

public class CreateUnitDtoValidator : AbstractValidator<CreateUnitDto>
{
    public CreateUnitDtoValidator(IUnitRepository unitRepository)
    {
        RuleFor(x => x.UnitName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Unit name is required.")
            .Length(2, 100).WithMessage("Unit name must be between 2 and 100 characters.")
            .MustAsync(async (unitName, cancellationToken) =>
            {
                bool exists = await unitRepository.UnitNameExistsAsync(unitName, null, cancellationToken);
                return !exists;
            })
            .WithMessage("Unit name already exists.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
