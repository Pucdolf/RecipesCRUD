using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Core.DTO;
using Cookbook.Core.Helpers;
using Cookbook.Core.ServiceContracts;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Cookbook.Core.Services;

/// <summary>
///     Implements IRecipesService business logic for manipulating Recipe entities, backed by AppDbContext
/// </summary>
public class RecipesAdderService : IRecipesAdderService
{
    private readonly IDiagnosticContext _diagnosticContext;
    private readonly ILogger<RecipesAdderService> _logger;
    private readonly IRecipesRepository _recipesRepository;

    /// <summary>
    ///     Creates a new RecipeService using the given database context
    /// </summary>
    /// <param name="recipesRepository">Database context used to read and write Recipe entities</param>
    /// <param name="logger"></param>
    /// <param name="diagnosticContext"></param>
    public RecipesAdderService(
        IRecipesRepository recipesRepository,
        ILogger<RecipesAdderService> logger,
        IDiagnosticContext diagnosticContext)
    {
        _recipesRepository = recipesRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    /// <summary>
    ///     Adds a recipe object to the existing list of recipes
    /// </summary>
    /// <param name="recipeAddRequest">Recipe to add</param>
    /// <returns>Returns the same recipe details along with newly generated RecipeId</returns>
    public async Task<RecipeResponse?> AddRecipe(RecipeAddRequest? recipeAddRequest)
    {
        if (recipeAddRequest == null)
            throw new ArgumentNullException(nameof(recipeAddRequest), "Recipe cannot be null");

        ValidationHelper.ModelValidation(recipeAddRequest);

        var recipe = recipeAddRequest.ToRecipe();
        recipe.RecipeId = Guid.NewGuid();
        await _recipesRepository.AddRecipe(recipe);
        return recipe.ToRecipeResponse();
    }
}