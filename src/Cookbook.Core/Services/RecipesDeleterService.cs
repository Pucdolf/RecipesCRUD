using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Core.ServiceContracts;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Cookbook.Core.Services;

/// <summary>
///     Implements IRecipesService business logic for manipulating Recipe entities, backed by AppDbContext
/// </summary>
public class RecipesDeleterService : IRecipesDeleterService
{
    private readonly IDiagnosticContext _diagnosticContext;
    private readonly ILogger<RecipesDeleterService> _logger;
    private readonly IRecipesRepository _recipesRepository;

    /// <summary>
    ///     Creates a new RecipeService using the given database context
    /// </summary>
    /// <param name="recipesRepository">Database context used to read and write Recipe entities</param>
    /// <param name="logger"></param>
    /// <param name="diagnosticContext"></param>
    public RecipesDeleterService(
        IRecipesRepository recipesRepository,
        ILogger<RecipesDeleterService> logger,
        IDiagnosticContext diagnosticContext)
    {
        _recipesRepository = recipesRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    /// <summary>
    ///     Deletes recipe based on given id
    /// </summary>
    /// <param name="recipeId">The id of recipe to be deleted</param>
    /// <returns>True if deletion is successful, false if not</returns>
    public async Task<bool> DeleteRecipe(Guid? recipeId)
    {
        if (recipeId is null) throw new ArgumentNullException(nameof(recipeId));
        var recipe = await _recipesRepository.GetRecipeById(recipeId.Value);
        if (recipe == null) return false;
        await _recipesRepository.DeleteRecipeById(recipeId.Value);

        return true;
    }
}