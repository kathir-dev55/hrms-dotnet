using FluentValidation;
using WebApi.DTOs;
using WebApi.Repositories;

namespace WebApi.Validators;

/// <summary>
/// The controller passes the route unitId in via ValidationContext.RootContextData["UnitId"]
/// so the uniqueness check can exclude the unit's own current row.
/// </summary>
public class UpdateUnitDtoValidator : AbstractValidator<UpdateUnitDto>
{
    public const string UnitIdContextKey = "UnitId";

    public UpdateUnitDtoValidator(IUnitRepository unitRepository)
    {
        RuleFor(x => x.UnitName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Unit name is required.")
            .Length(2, 100).WithMessage("Unit name must be between 2 and 100 characters.")
            .MustAsync(async (dto, unitName, context, cancellationToken) =>
            {
                int? currentUnitId = GetCurrentUnitId(context);
                bool exists = await unitRepository.UnitNameExistsAsync(unitName, currentUnitId, cancellationToken);
                return !exists;
            })
            .WithMessage("Unit name already exists.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }

    private static int? GetCurrentUnitId(ValidationContext<UpdateUnitDto> context)
    {
        if (context.RootContextData.TryGetValue(UnitIdContextKey, out object? value) && value is int unitId)
        {
            return unitId;
        }

        return null;
    }
}
