using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;

namespace CRUD.ServicesContracts;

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
    Task<RecipeResponse?> AddRecipe(RecipeAddRequest? recipeAddRequest);

    /// <summary>
    ///     Returns all existing recipes
    /// </summary>
    /// <returns>Returns a list of objects of RecipeResponse type</returns>
    Task<List<RecipeResponse>?> GetAllRecipes();

    /// <summary>
    ///     Returns Recipe object based on given id
    /// </summary>
    /// <param name="id">The id of the recipe being searched</param>
    /// <returns>RecipeResponse object with given id</returns>
    Task<RecipeResponse?> GetRecipeByRecipeId(Guid? id);

    /// <summary>
    ///     Returns all Recipe objects matching  with the given search field and search string
    /// </summary>
    /// <param name="searchBy">Search field to search</param>
    /// <param name="searchString">Search string to search</param>
    /// <returns>Returns all matching recipes based on the given search field and search string</returns>
    Task<List<RecipeResponse>?> GetFilteredRecipes(string searchBy, string? searchString);


    /// <summary>
    ///     Returns sorted list of Recipes based on given arguments
    /// </summary>
    /// <param name="allRecipes">List of recipes to sort</param>
    /// <param name="sortBy">Parameter defining the sorting </param>
    /// <param name="sortOrder">Parameter defining the sorting order</param>
    /// <returns>Returns List of RecipeResponses sorted based on sortBy and sortOrder</returns>
    Task<List<RecipeResponse>?> GetSortedRecipes(
        List<RecipeResponse> allRecipes,
        string sortBy,
        SortOrderOptions sortOrder);


    /// <summary>
    ///     Updated Recipe data based on given id
    /// </summary>
    /// <param name="recipeUpdateRequest"></param>
    /// <returns>Returns updated recipe as RecipeResponse type</returns>
    Task<RecipeResponse?> UpdateRecipe(RecipeUpdateRequest? recipeUpdateRequest);


    /// <summary>
    ///     Deletes recipe based on given id
    /// </summary>
    /// <param name="recipeId">The id of recipe to be deleted</param>
    /// <returns>True if deletion is successfull, false if not</returns>
    Task<bool> DeleteRecipe(Guid? recipeId);

    /// <summary>
    ///     Exports all recipes as a CSV file
    /// </summary>
    /// <returns>A MemoryStream containing the CSV representation of all recipes</returns>
    Task<MemoryStream> GetRecipesCSV();

    /// <summary>
    ///     Exports all recipes as an Excel (.xlsx) file
    /// </summary>
    /// <returns>A MemoryStream containing the Excel representation of all recipes</returns>
    Task<MemoryStream> GetRecipesExcel();
}