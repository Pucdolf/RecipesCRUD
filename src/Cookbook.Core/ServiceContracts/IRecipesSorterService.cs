using Cookbook.Core.DTO;
using Cookbook.Core.Enums;

namespace Cookbook.Core.ServiceContracts;

/// <summary>
///     Represents business logic for manipulating Recipe object
/// </summary>
public interface IRecipesSorterService
{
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
}