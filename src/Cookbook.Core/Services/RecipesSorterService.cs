using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Core.DTO;
using Cookbook.Core.Enums;
using Cookbook.Core.ServiceContracts;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Cookbook.Core.Services;

/// <summary>
///     Implements IRecipesService business logic for manipulating Recipe entities, backed by AppDbContext
/// </summary>
public class RecipesSorterService : IRecipesSorterService
{
    private readonly IDiagnosticContext _diagnosticContext;
    private readonly ILogger<RecipesSorterService> _logger;
    private readonly IRecipesRepository _recipesRepository;

    /// <summary>
    ///     Creates a new RecipeService using the given database context
    /// </summary>
    /// <param name="recipesRepository">Database context used to read and write Recipe entities</param>
    /// <param name="logger"></param>
    /// <param name="diagnosticContext"></param>
    public RecipesSorterService(
        IRecipesRepository recipesRepository,
        ILogger<RecipesSorterService> logger,
        IDiagnosticContext diagnosticContext)
    {
        _recipesRepository = recipesRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    /// <summary>
    ///     Returns sorted list of Recipes based on given arguments
    /// </summary>
    /// <param name="allRecipes">List of recipes to sort</param>
    /// <param name="sortBy">Name of the RecipeResponse property to sort by</param>
    /// <param name="sortOrder">Ascending or descending sort order</param>
    /// <returns>Returns list of RecipeResponses sorted based on sortBy and sortOrder</returns>
    public async Task<List<RecipeResponse>?> GetSortedRecipes(
        List<RecipeResponse> allRecipes,
        string sortBy,
        SortOrderOptions sortOrder)
    {
        _logger.LogInformation("{ServiceName}.{MethodName} method",
            nameof(RecipesDeleterService),
            nameof(GetSortedRecipes));
        Func<RecipeResponse, IComparable?>? keySelector = sortBy switch
        {
            nameof(RecipeResponse.RecipeName) => recipe => recipe.RecipeName,
            nameof(RecipeResponse.AuthorMail) => recipe => recipe.AuthorMail,
            nameof(RecipeResponse.PublishedOn) => recipe => recipe.PublishedOn,
            nameof(RecipeResponse.Difficulty) => recipe => recipe.Difficulty,
            nameof(RecipeResponse.CountryName) => recipe => recipe.CountryName,
            nameof(RecipeResponse.Instructions) => recipe => recipe.Instructions,
            nameof(RecipeResponse.IsVegetarian) => recipe => recipe.IsVegetarian,
            _ => null
        };

        if (keySelector is null) return allRecipes;

        var sortedRecipes = sortOrder == SortOrderOptions.Desc
            ? allRecipes.OrderByDescending(keySelector)
            : allRecipes.OrderBy(keySelector);

        return [.. sortedRecipes];
    }
}