using FluentValidation.Results;
using WebApi.DTOs;

namespace WebApi.Validators;

public static class ValidationResultExtensions
{
    public static ValidationErrorResponse ToErrorResponse(this ValidationResult result) =>
        new()
        {
            Errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
        };
}
