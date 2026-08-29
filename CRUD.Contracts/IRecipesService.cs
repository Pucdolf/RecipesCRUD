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

    /// <summary>
    ///     Returns Recipe object based on given id
    /// </summary>
    /// <param name="id">The id of the recipe being searched</param>
    /// <returns>RecipeResponse object with given id</returns>
    RecipeResponse? GetRecipeByRecipeId(Guid? id);

    /// <summary>
    ///     Returns all Recipe objects matching  with the given search field and search string
    /// </summary>
    /// <param name="searchBy">Search field to search</param>
    /// <param name="searchString">Search string to search</param>
    /// <returns>Returns all matching recipes based on the given search field and search string</returns>
    List<RecipeResponse>? GetFilteredRecipes(string searchBy, string? searchString);
}