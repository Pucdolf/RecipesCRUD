using CRUD.ServicesContracts.DTO;

namespace CRUD.ServicesContracts;

/// <summary>
///     Represents business logic for manipulating Recipe object
/// </summary>
public interface IRecipesGetterService
{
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