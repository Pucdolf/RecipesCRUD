using CRUD.Contracts;
using CRUD.Entities;
using CRUD.Services.Helpers;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;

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

    public List<RecipeResponse>? GetFilteredRecipes(string searchBy, string? searchString)
    {
        var allRecipes = GetAllRecipes();
        List<RecipeResponse>? matchingRecipes;

        if (string.IsNullOrEmpty(searchBy) || string.IsNullOrEmpty(searchString))
            return allRecipes;

        switch (searchBy)
        {
            case nameof(Recipe.RecipeName):
                matchingRecipes = allRecipes?.Where(recipe =>
                    string.IsNullOrEmpty(recipe.RecipeName) ||
                    recipe.RecipeName.Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(Recipe.AuthorMail):
                matchingRecipes = allRecipes?.Where(recipe =>
                    string.IsNullOrEmpty(recipe.AuthorMail) ||
                    recipe.AuthorMail.Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(Recipe.PublishedOn):
                matchingRecipes = allRecipes?.Where(recipe =>
                    recipe.PublishedOn == null ||
                    recipe.PublishedOn.Value.ToString("dd MM yyyy").Contains(
                        searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(Recipe.Difficulty):
                matchingRecipes = allRecipes?.Where(recipe =>
                    string.IsNullOrEmpty(recipe.Difficulty) ||
                    recipe.Difficulty.ToString().Contains(
                        searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(Recipe.CountryId):
                matchingRecipes = allRecipes?.Where(recipe =>
                    recipe.CountryId != null &&
                    recipe.CountryId.Value.ToString().Contains(
                        searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                break;

            case nameof(Recipe.Instructions):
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

        var sortedRecipes = (sortyBy: sortBy, sortOrder)
            switch
            {
                (nameof(RecipeResponse.RecipeName), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.RecipeName,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.RecipeName), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.RecipeName,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.AuthorMail), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.AuthorMail,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.AuthorMail), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.AuthorMail,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.PublishedOn), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.PublishedOn).ToList(),

                (nameof(RecipeResponse.PublishedOn), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.PublishedOn).ToList(),

                (nameof(RecipeResponse.DaysSincePublished), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.DaysSincePublished).ToList(),

                (nameof(RecipeResponse.DaysSincePublished), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.DaysSincePublished).ToList(),

                (nameof(RecipeResponse.Difficulty), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.Difficulty,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.Difficulty), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.Difficulty,
                        StringComparer.OrdinalIgnoreCase).ToList(),
                (nameof(RecipeResponse.CountryName), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.CountryName,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.CountryName), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.CountryName,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.Instructions), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.Instructions,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.Instructions), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.Instructions,
                        StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(RecipeResponse.IsVegetarian), SortOrderOptions.Desc)
                    => allRecipes.OrderByDescending(r => r.IsVegetarian).ToList(),

                (nameof(RecipeResponse.IsVegetarian), SortOrderOptions.Asc)
                    => allRecipes.OrderBy(r => r.IsVegetarian).ToList(),

                _ => allRecipes
            };

        return sortedRecipes;
    }

    private RecipeResponse ConvertToRecipeResponse(Recipe recipe)
    {
        var recipeResponse = recipe.ToRecipeResponse();
        recipeResponse.CountryName = _countriesService.GetCountryById(recipe.CountryId)?.CountryName;
        return recipeResponse;
    }
}