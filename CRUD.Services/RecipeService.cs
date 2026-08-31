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
    private readonly ICountriesService _countriesService;
    private readonly List<Recipe> _recipes;

    public RecipeService(bool initialize = true)
    {
        _recipes = new List<Recipe>();
        _countriesService = new CountriesService();
        if (initialize)
            _recipes.AddRange(new List<Recipe>
            {
                new()
                {
                    RecipeId = Guid.Parse("F30F5EC5-FD39-4781-A4AB-D2B244F56D26"),
                    RecipeName = "Cheeseburger",
                    AuthorMail = "john.doe@example.com",
                    CountryId = Guid.Parse("6B9E8CCF-DCBC-41F5-BEC7-68DE05A454C3"), // United States
                    PublishedOn = new DateTime(2023, 4, 12, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Easy.ToString(),
                    Instructions = "Grill the patty, add cheese, assemble the burger.",
                    IsVegetarian = false
                },
                new()
                {
                    RecipeId = Guid.Parse("1A2B3C4D-5E6F-4A7B-8C9D-0E1F2A3B4C5D"),
                    RecipeName = "Bigos",
                    AuthorMail = "anna.kowalska@example.com",
                    CountryId = Guid.Parse("72449307-C8D7-4800-B940-B6420F31ADF4"), // Poland
                    PublishedOn = new DateTime(2022, 11, 3, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Hard.ToString(),
                    Instructions = "Simmer sauerkraut, cabbage and meat for several hours.",
                    IsVegetarian = false
                },
                new()
                {
                    RecipeId = Guid.Parse("2B3C4D5E-6F7A-4B8C-9D0E-1F2A3B4C5D6E"),
                    RecipeName = "Ramen",
                    AuthorMail = "kenji.tanaka@example.com",
                    CountryId = Guid.Parse("3078BCA4-500E-444F-A3E8-4A8EC14B76A6"), // Japan
                    PublishedOn = new DateTime(2023, 1, 20, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Expert.ToString(),
                    Instructions = "Prepare broth for 12 hours, cook noodles, assemble toppings.",
                    IsVegetarian = false
                },
                new()
                {
                    RecipeId = Guid.Parse("3C4D5E6F-7A8B-4C9D-0E1F-2A3B4C5D6E7F"),
                    RecipeName = "Croissant",
                    AuthorMail = "marie.dubois@example.com",
                    CountryId = Guid.Parse("ABCD7DC4-578C-4A02-85CC-A83F74C8CB6F"), // France
                    PublishedOn = new DateTime(2021, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Hard.ToString(),
                    Instructions = "Laminate the dough with butter and proof before baking.",
                    IsVegetarian = true
                },
                new()
                {
                    RecipeId = Guid.Parse("4D5E6F7A-8B9C-4D0E-1F2A-3B4C5D6E7F8A"),
                    RecipeName = "Margherita Pizza",
                    AuthorMail = "luca.rossi@example.com",
                    CountryId = Guid.Parse("10CC6EB0-458D-43AF-B094-A4D0EEFDD3C1"), // Italy
                    PublishedOn = new DateTime(2023, 6, 2, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Normal.ToString(),
                    Instructions = "Top the dough with tomato sauce, mozzarella and basil, then bake.",
                    IsVegetarian = true
                },
                new()
                {
                    RecipeId = Guid.Parse("5E6F7A8B-9C0D-4E1F-2A3B-4C5D6E7F8A9B"),
                    RecipeName = "Apple Pie",
                    AuthorMail = "john.doe@example.com",
                    CountryId = Guid.Parse("6B9E8CCF-DCBC-41F5-BEC7-68DE05A454C3"), // United States
                    PublishedOn = new DateTime(2022, 10, 30, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Normal.ToString(),
                    Instructions = "Fill the pastry with spiced apples and bake until golden.",
                    IsVegetarian = true
                },
                new()
                {
                    RecipeId = Guid.Parse("6F7A8B9C-0D1E-4F2A-3B4C-5D6E7F8A9B0C"),
                    RecipeName = "Pierogi",
                    AuthorMail = "anna.kowalska@example.com",
                    CountryId = Guid.Parse("72449307-C8D7-4800-B940-B6420F31ADF4"), // Poland
                    PublishedOn = new DateTime(2023, 3, 8, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Normal.ToString(),
                    Instructions = "Fill dumpling dough with potato and cheese, then boil.",
                    IsVegetarian = true
                },
                new()
                {
                    RecipeId = Guid.Parse("7A8B9C0D-1E2F-4A3B-4C5D-6E7F8A9B0C1D"),
                    RecipeName = "Sushi Rolls",
                    AuthorMail = "kenji.tanaka@example.com",
                    CountryId = Guid.Parse("3078BCA4-500E-444F-A3E8-4A8EC14B76A6"), // Japan
                    PublishedOn = new DateTime(2023, 7, 19, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Hard.ToString(),
                    Instructions = "Season the rice, layer fillings on nori, and roll tightly.",
                    IsVegetarian = false
                },
                new()
                {
                    RecipeId = Guid.Parse("8B9C0D1E-2F3A-4B4C-5D6E-7F8A9B0C1D2E"),
                    RecipeName = "Ratatouille",
                    AuthorMail = "marie.dubois@example.com",
                    CountryId = Guid.Parse("ABCD7DC4-578C-4A02-85CC-A83F74C8CB6F"), // France
                    PublishedOn = new DateTime(2022, 8, 25, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Easy.ToString(),
                    Instructions = "Stew sliced vegetables together with herbs and olive oil.",
                    IsVegetarian = true
                },
                new()
                {
                    RecipeId = Guid.Parse("9C0D1E2F-3A4B-4C5D-6E7F-8A9B0C1D2E3F"),
                    RecipeName = "Tiramisu",
                    AuthorMail = "luca.rossi@example.com",
                    CountryId = Guid.Parse("10CC6EB0-458D-43AF-B094-A4D0EEFDD3C1"), // Italy
                    PublishedOn = new DateTime(2023, 2, 14, 0, 0, 0, DateTimeKind.Utc),
                    Difficulty = DifficultyOptions.Easy.ToString(),
                    Instructions = "Layer coffee-soaked ladyfingers with mascarpone cream and cocoa.",
                    IsVegetarian = true
                }
            });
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

        return _recipes.Select(r => ConvertToRecipeResponse(r)).ToList();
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

        var recipe = _recipes.FirstOrDefault(r => r.RecipeId == recipeUpdateRequest.RecipeId);

        if (recipe == null) throw new ArgumentException("Given recipe id doesn't exist");

        recipe.RecipeName = recipeUpdateRequest.RecipeName;
        recipe.AuthorMail = recipeUpdateRequest.AuthorMail;
        recipe.CountryId = recipeUpdateRequest.CountryId;
        recipe.Difficulty = recipeUpdateRequest.Difficulty.ToString();
        recipe.Instructions = recipeUpdateRequest.Instructions;
        recipe.IsVegetarian = recipeUpdateRequest.IsVegetarian;
        recipe.PublishedOn = recipeUpdateRequest.PublishedOn;

        return ConvertToRecipeResponse(recipe);
    }

    public bool DeleteRecipe(Guid? recipeId)
    {
        if (recipeId is null) throw new ArgumentNullException(nameof(recipeId));

        var recipe = _recipes.FirstOrDefault(r => r.RecipeId == recipeId);
        if (recipe == null) return false;

        return _recipes.Remove(recipe);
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