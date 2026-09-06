using System.Reflection;
using CRUD.Contracts;
using CRUD.Entities;
using CRUD.Services.Helpers;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;

namespace CRUD.Services;

public class RecipeService : IRecipesService
{
    private readonly AppDbContext _appDbContext;
    private readonly ICountriesService _countriesService;

    public RecipeService(
        AppDbContext appDbContext, ICountriesService countriesService)
    {
        _appDbContext = appDbContext;
        _countriesService = countriesService;
    }

    public RecipeResponse? AddRecipe(RecipeAddRequest? recipeAddRequest)
    {
        if (recipeAddRequest == null)
            throw new ArgumentNullException(nameof(recipeAddRequest), "Recipe cannot be null");

        ValidationHelper.ModelValidation(recipeAddRequest);

        var recipe = recipeAddRequest.ToRecipe();
        recipe.RecipeId = Guid.NewGuid();
        // _appDbContext.Recipes.Add(recipe);
        // _appDbContext.SaveChanges(); 
        _appDbContext.sp_InsertRecipe(recipe);

        return ConvertToRecipeResponse(recipe);
    }

    public List<RecipeResponse>? GetAllRecipes()
    {
        if (_appDbContext is null) return null;

        // return _appDbContext.Recipes.ToList()
        //     .Select(ConvertToRecipeResponse).ToList();

        //stored procedure
        return _appDbContext.sp_GetAllRecipes()
            .Select(ConvertToRecipeResponse).ToList();
    }

    public RecipeResponse? GetRecipeByRecipeId(Guid? id)
    {
        if (id == null) return null;

        var recipe = _appDbContext.Recipes.FirstOrDefault(r => r.RecipeId == id);

        if (recipe == null) return null;
        return ConvertToRecipeResponse(recipe);
    }

    public List<RecipeResponse>? GetFilteredRecipes(string searchBy, string? searchString)
    {
        var allRecipes = GetAllRecipes();
        List<RecipeResponse>? matchingRecipes;

        if (string.IsNullOrEmpty(searchBy) || string.IsNullOrEmpty(searchString))
            return allRecipes;

        switch (searchBy)
        {
            case nameof(RecipeResponse.RecipeName):
                matchingRecipes = allRecipes?.Where(recipe =>
                    string.IsNullOrEmpty(recipe.RecipeName) ||
                    recipe.RecipeName.Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(RecipeResponse.AuthorMail):
                matchingRecipes = allRecipes?.Where(recipe =>
                    string.IsNullOrEmpty(recipe.AuthorMail) ||
                    recipe.AuthorMail.Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(RecipeResponse.PublishedOn):
                matchingRecipes = allRecipes?.Where(recipe =>
                    recipe.PublishedOn == null ||
                    recipe.PublishedOn.Value.ToString("dd MM yyyy").Contains(
                        searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(RecipeResponse.Difficulty):
                matchingRecipes = allRecipes?.Where(recipe =>
                    string.IsNullOrEmpty(recipe.Difficulty) ||
                    recipe.Difficulty.ToString().Contains(
                        searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(RecipeResponse.CountryId):
                matchingRecipes = allRecipes?.Where(recipe =>
                    recipe.CountryId != null &&
                    recipe.CountryId.Value.ToString().Contains(
                        searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(RecipeResponse.Instructions):
                matchingRecipes = allRecipes?.Where(recipe =>
                    string.IsNullOrEmpty(recipe.Instructions) ||
                    recipe.Instructions.Contains(
                        searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            default:
                matchingRecipes = allRecipes;
                break;
        }

        return matchingRecipes;
    }

    public List<RecipeResponse>? GetSortedRecipes(
        List<RecipeResponse> allRecipes,
        string sortBy, SortOrderOptions sortOrder)
    {
        if (string.IsNullOrEmpty(sortBy)) return allRecipes;
        var property = typeof(RecipeResponse).GetProperty(
            sortBy,
            BindingFlags.Public | //tylko public
            BindingFlags.Instance | //bez static
            BindingFlags.IgnoreCase);

        if (property == null) return allRecipes;

        var comparer = Comparer<object?>.Create(CompareValues);
        var sortedRecipes =
            sortOrder == SortOrderOptions.Desc
                ? allRecipes.OrderByDescending(recipe => property.GetValue(recipe), comparer)
                : allRecipes.OrderBy(recipe => property.GetValue(recipe), comparer);

        return sortedRecipes.ToList();
    }

    public RecipeResponse? UpdateRecipe(RecipeUpdateRequest? recipeUpdateRequest)
    {
        if (recipeUpdateRequest == null) throw new ArgumentNullException(nameof(recipeUpdateRequest));

        ValidationHelper.ModelValidation(recipeUpdateRequest);

        var recipe = _appDbContext.Recipes.FirstOrDefault(r => r.RecipeId == recipeUpdateRequest.RecipeId);

        if (recipe == null) throw new ArgumentException("Given recipe id doesn't exist");

        recipe.RecipeName = recipeUpdateRequest.RecipeName;
        recipe.AuthorMail = recipeUpdateRequest.AuthorMail;
        recipe.CountryId = recipeUpdateRequest.CountryId;
        recipe.Difficulty = recipeUpdateRequest.Difficulty.ToString();
        recipe.Instructions = recipeUpdateRequest.Instructions;
        recipe.IsVegetarian = recipeUpdateRequest.IsVegetarian;
        recipe.PublishedOn = recipeUpdateRequest.PublishedOn;
        _appDbContext.SaveChanges();

        return ConvertToRecipeResponse(recipe);
    }

    public bool DeleteRecipe(Guid? recipeId)
    {
        if (recipeId is null) throw new ArgumentNullException(nameof(recipeId));

        var recipe = _appDbContext.Recipes.FirstOrDefault(r => r.RecipeId == recipeId);
        if (recipe == null) return false;
        _appDbContext.Recipes.Remove(recipe);
        _appDbContext.SaveChanges();

        return true;
    }

    private static int CompareValues(object? x, object? y)
    {
        return x is string sx &&
               y is string sy
            ? string.Compare(sx, sy, StringComparison.OrdinalIgnoreCase)
            : Comparer<object>.Default.Compare(x!, y!);
    }

    private RecipeResponse ConvertToRecipeResponse(Recipe recipe)
    {
        var recipeResponse = recipe.ToRecipeResponse();
        recipeResponse.CountryName = _countriesService.GetCountryById(recipe.CountryId)?.CountryName;
        return recipeResponse;
    }
}