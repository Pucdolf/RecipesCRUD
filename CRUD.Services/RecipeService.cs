using CRUD.Contracts;
using CRUD.Entities;
using CRUD.Services.Helpers;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;

namespace CRUD.Services;

public class RecipeService : IRecipesService
{
    private readonly ICountriesService _countriesService;
    private readonly List<Recipe> _recipes;

    public RecipeService()
    {
        _recipes = new List<Recipe>();
        _countriesService = new CountriesService();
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
        if (_recipes is null) return null;

        return _recipes.Select(r => r.ToRecipeResponse()).ToList();
    }

    public RecipeResponse? GetRecipeByRecipeId(Guid? id)
    {
        if (id == null) return null;

        var recipe = _recipes.FirstOrDefault(r => r.RecipeId == id);

        if (recipe == null) return null;
        return ConvertToRecipeResponse(recipe);
    }

    private RecipeResponse ConvertToRecipeResponse(Recipe recipe)
    {
        var recipeResponse = recipe.ToRecipeResponse();
        recipeResponse.CountryName = _countriesService.GetCountryById(recipe.CountryId)?.CountryName;
        return recipeResponse;
    }
}