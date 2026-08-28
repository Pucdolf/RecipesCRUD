using CRUD.Contracts;
using CRUD.Entities;
using CRUD.Services.Helpers;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;

namespace CRUD.Services;

public class RecipeService :  IRecipesService
{
    private readonly ICountriesService _countriesService;
    private readonly List<Recipe> _recipes;

    public RecipeService(ICountriesService countriesService)
    {
        _recipes = new List<Recipe>();
        _countriesService = countriesService;
    }

    public RecipeResponse? AddRecipe(RecipeAddRequest? recipeAddRequest)
    {
        if (recipeAddRequest == null)
            throw new ArgumentNullException(nameof(recipeAddRequest), "Recipe cannot be null");

        ValidationHelper.ModelValidation(recipeAddRequest);

        var recipe = recipeAddRequest.ToRecipe();
        recipe.RecipeId = Guid.NewGuid();
        _recipes.Add(recipe);

        return ConvertToRecipeResponse(recipe);
    }

    public List<RecipeResponse>? GetAllRecipes()
    {
        throw new NotImplementedException();
    }

    private RecipeResponse ConvertToRecipeResponse(Recipe recipe)
    {
        var recipeResponse = recipe.ToRecipeResponse();
        recipeResponse.CountryName = _countriesService.GetCountryById(recipe.CountryId)?.CountryName;
        return recipeResponse;
    }
}