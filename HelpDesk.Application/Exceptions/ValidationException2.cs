using FluentValidation.Results;

namespace HelpDesk.Application.Exceptions;

public class ValidationException2 : Exception
{
    public List<string> ValidationErrors { get; set; } = [];

    public ValidationException2(string errorMessage)
    {
        ValidationErrors.Add(errorMessage);
    }

    public ValidationException2(ValidationResult validationResult)
    {
        foreach (var i in validationResult.Errors)
        {
            ValidationErrors.Add(i.ErrorMessage);
        }
    }
}
