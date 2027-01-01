using System.ComponentModel.DataAnnotations;

namespace GradeManager.Core.Services;

/// <summary>A problem the user can fix. Its message is written to be shown on screen.</summary>
public class AppException(string message, Exception? inner = null) : Exception(message, inner);

public static class ModelValidator
{
    /// <summary>Checks the validation attributes on a model and reports the first failure.</summary>
    public static void Check(object model)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(
                model, new ValidationContext(model), results, validateAllProperties: true))
        {
            throw new AppException(results[0].ErrorMessage ?? "Check the details and try again.");
        }
    }
}
