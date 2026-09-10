
using System.ComponentModel.DataAnnotations;

namespace CRUD.Services.Helpers;

/// <summary>
///     Helper for validating DTO objects against their DataAnnotations attributes
/// </summary>
public class ValidationHelper
{
    /// <summary>
    ///     Validates the given object against its DataAnnotations attributes
    /// </summary>
    /// <param name="obj">The object to validate</param>
    /// <exception cref="ArgumentException">Thrown when validation fails, with the first validation error message</exception>
    public static void ModelValidation(object obj)
    {
        var validationContext = new ValidationContext(obj);
        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(obj, validationContext, validationResults, true);

        if (!isValid) throw new ArgumentException(validationResults.FirstOrDefault()?.ErrorMessage);
    }
}