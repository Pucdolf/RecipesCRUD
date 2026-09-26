using Cookbook.Core.Domain.Exceptions;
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
public class RecipesUpdaterService : IRecipesUpdaterService
{
    private readonly IDiagnosticContext _diagnosticContext;
    private readonly ILogger<RecipesUpdaterService> _logger;
    private readonly IRecipesRepository _recipesRepository;

    /// <summary>
    ///     Creates a new RecipeService using the given database context
    /// </summary>
    /// <param name="recipesRepository">Database context used to read and write Recipe entities</param>
    /// <param name="logger"></param>
    /// <param name="diagnosticContext"></param>
    public RecipesUpdaterService(
        IRecipesRepository recipesRepository,
        ILogger<RecipesUpdaterService> logger,
        IDiagnosticContext diagnosticContext)
    {
        _recipesRepository = recipesRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    /// <summary>
    ///     Updates Recipe data based on given id
    /// </summary>
    /// <param name="recipeUpdateRequest">The updated recipe data, including the id of the recipe to update</param>
    /// <returns>Returns updated recipe as RecipeResponse type</returns>
    public async Task<RecipeResponse?> UpdateRecipe(RecipeUpdateRequest? recipeUpdateRequest)
    {
        if (recipeUpdateRequest == null) throw new ArgumentNullException(nameof(recipeUpdateRequest));

        ValidationHelper.ModelValidation(recipeUpdateRequest);

        var recipe = await _recipesRepository.GetRecipeById(recipeUpdateRequest.RecipeId);

        if (recipe == null) throw new InvalidRecipeIdException("Given recipe id doesn't exist");

        recipe.RecipeName = recipeUpdateRequest.RecipeName;
        recipe.AuthorMail = recipeUpdateRequest.AuthorMail;
        recipe.CountryId = recipeUpdateRequest.CountryId;
        recipe.Difficulty = recipeUpdateRequest.Difficulty.ToString();
        recipe.Instructions = recipeUpdateRequest.Instructions;
        recipe.IsVegetarian = recipeUpdateRequest.IsVegetarian;
        recipe.PublishedOn = recipeUpdateRequest.PublishedOn;
        await _recipesRepository.UpdateRecipe(recipe);
        return recipe.ToRecipeResponse();
    }
}