using CRUD.ServicesContracts.DTO;

namespace CRUD.Contracts;

/// <summary>
///     Represents business logic for manipulating Recipe object
/// </summary>
public interface IRecipesService
{
    /// <summary>
    ///     Adds a recipe object to the existing list of recipes
    /// </summary>
    /// <param name="recipeAddRequest">Recipe to add </param>
    /// <returns>Returns the same recipe details along with newly generated RecipeId </returns>
    RecipeResponse? AddRecipe(RecipeAddRequest? recipeAddRequest);

    /// <summary>
    ///     Returns all existing recipes
    /// </summary>
    /// <returns>Returns a list of objects of RecipeResponse type</returns>
    List<RecipeResponse>? GetAllRecipes();

    RecipeResponse? GetRecipeByRecipeId(Guid? id);
}