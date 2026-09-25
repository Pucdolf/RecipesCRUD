using CRUD.ServicesContracts.DTO;

namespace CRUD.ServicesContracts;

/// <summary>
///     Represents business logic for manipulating Recipe object
/// </summary>
public interface IRecipesAdderService
{
    /// <summary>
    ///     Adds a recipe object to the existing list of recipes
    /// </summary>
    /// <param name="recipeAddRequest">Recipe to add </param>
    /// <returns>Returns the same recipe details along with newly generated RecipeId </returns>
    Task<RecipeResponse?> AddRecipe(RecipeAddRequest? recipeAddRequest);
}