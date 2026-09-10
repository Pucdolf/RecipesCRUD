using CRUD.Contracts;
using CRUD.Entities;
using CRUD.Services.Helpers;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Services;

public class RecipeService : IRecipesService
{
    private readonly AppDbContext _appDbContext;

    public RecipeService(
        AppDbContext appDbContext, ICountriesService countriesService)
    {
        _appDbContext = appDbContext;
    }

    public async Task<RecipeResponse?> AddRecipe(RecipeAddRequest? recipeAddRequest)
    {
        if (recipeAddRequest == null)
            throw new ArgumentNullException(nameof(recipeAddRequest), "Recipe cannot be null");

        ValidationHelper.ModelValidation(recipeAddRequest);

        var recipe = recipeAddRequest.ToRecipe();
        recipe.RecipeId = Guid.NewGuid();
        await _appDbContext.Recipes.AddAsync(recipe);
        await _appDbContext.SaveChangesAsync();
        // _appDbContext.sp_InsertRecipe(recipe);

        return recipe.ToRecipeResponse();
    }

    public async Task<List<RecipeResponse>?> GetAllRecipes()
    {
        //stored procedure
        // return _appDbContext.sp_GetAllRecipes()
        //     .Select(r => r.ToRecipeResponse).ToList();

        var recipes = await _appDbContext.Recipes.Include("Country").ToListAsync();
        return recipes.Select(r => r.ToRecipeResponse()).ToList();
    }

    public async Task<RecipeResponse?> GetRecipeByRecipeId(Guid? id)
    {
        if (id == null) return null;

        var recipe = await _appDbContext.Recipes
            .Include("Country").FirstOrDefaultAsync(r => r.RecipeId == id);

        return recipe?.ToRecipeResponse();
    }

    public async Task<List<RecipeResponse>?> GetFilteredRecipes(string searchBy, string? searchString)
    {
        var allRecipes = await GetAllRecipes();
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

    public async Task<bool> DeleteRecipe(Guid? recipeId)
    {
        if (recipeId is null) throw new ArgumentNullException(nameof(recipeId));

        var recipe = await _appDbContext.Recipes
            .FirstOrDefaultAsync(r => r.RecipeId == recipeId);
        if (recipe == null) return false;
        _appDbContext.Recipes.Remove(recipe);
        await _appDbContext.SaveChangesAsync();

        return true;
    }

    public async Task<RecipeResponse?> UpdateRecipe(RecipeUpdateRequest? recipeUpdateRequest)
    {
        if (recipeUpdateRequest == null) throw new ArgumentNullException(nameof(recipeUpdateRequest));

        ValidationHelper.ModelValidation(recipeUpdateRequest);

        var recipe = await _appDbContext.Recipes
            .FirstOrDefaultAsync(r => r.RecipeId == recipeUpdateRequest.RecipeId);

        if (recipe == null) throw new ArgumentException("Given recipe id doesn't exist");

        recipe.RecipeName = recipeUpdateRequest.RecipeName;
        recipe.AuthorMail = recipeUpdateRequest.AuthorMail;
        recipe.CountryId = recipeUpdateRequest.CountryId;
        recipe.Difficulty = recipeUpdateRequest.Difficulty.ToString();
        recipe.Instructions = recipeUpdateRequest.Instructions;
        recipe.IsVegetarian = recipeUpdateRequest.IsVegetarian;
        recipe.PublishedOn = recipeUpdateRequest.PublishedOn;
        await _appDbContext.SaveChangesAsync();

        return recipe.ToRecipeResponse();
    }

    public async Task<List<RecipeResponse>?> GetSortedRecipes(
        List<RecipeResponse> allRecipes,
        string sortBy,
        SortOrderOptions sortOrder)
    {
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

        return sortedRecipes.ToList();
    }
}