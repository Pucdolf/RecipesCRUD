namespace Cookbook.Core.ServiceContracts;

/// <summary>
///     Represents business logic for manipulating Recipe object
/// </summary>
public interface IRecipesDeleterService
{
    /// <summary>
    ///     Deletes recipe based on given id
    /// </summary>
    /// <param name="recipeId">The id of recipe to be deleted</param>
    /// <returns>True if deletion is successfull, false if not</returns>
    Task<bool> DeleteRecipe(Guid? recipeId);
}