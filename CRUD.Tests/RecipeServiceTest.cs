using System.Globalization;
using CRUD.Contracts;
using CRUD.Entities;
using CRUD.Services;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace CRUD.Tests;

public class RecipeServiceTest
{
    private readonly ICountriesService _countriesService;
    private readonly IRecipesService _recipesService;
    private readonly ITestOutputHelper _testOutputHelper;

    public RecipeServiceTest(ITestOutputHelper testOutputHelper)
    {
        var countriesInitialData = new List<Country>();
        var recipesInitialData = new List<Recipe>();

        var dbContextMock = new DbContextMock<AppDbContext>(new DbContextOptionsBuilder<AppDbContext>().Options);
        var dbContext = dbContextMock.Object;
        dbContextMock.CreateDbSetMock(t => t.Countries, countriesInitialData);
        dbContextMock.CreateDbSetMock(t => t.Recipes, recipesInitialData);

        _countriesService = new CountriesService(dbContext);
        _recipesService = new RecipeService(dbContext, _countriesService);
        _testOutputHelper = testOutputHelper;
    }


    #region GetSortedRecipes

    //When we sort based on RecipeName in Desc, it should return recipes list in descending on RecipeName
    [Fact]
    public async Task GetSortedRecipes_SearchByName()
    {
        var recipeResponsesFromAdd = await ArrangeTwoRecipes("Italian Pizza", "American Pizza");

        LogRecipes("Expected", recipeResponsesFromAdd);

        var allRecipes = await _recipesService.GetAllRecipes();

        if (allRecipes != null)
        {
            var recipeResponsesFromGet =
                await _recipesService.GetSortedRecipes(
                    allRecipes, nameof(RecipeResponse.RecipeName), SortOrderOptions.Desc);

            if (recipeResponsesFromGet != null)
            {
                LogRecipes("Actual", recipeResponsesFromGet);

                recipeResponsesFromAdd =
                [
                    .. recipeResponsesFromAdd
                        .OrderByDescending(recipeResponse => recipeResponse.RecipeName)
                ];

                for (var i = 0; i < recipeResponsesFromGet.Count; i++)
                    Assert.Equal(recipeResponsesFromAdd[i], recipeResponsesFromGet[i]);
            }
        }
    }

    #endregion

    #region GetFilteredRecipes

    //If the search text is empty and search by is "RecipeName", it should return all recipes
    [Fact]
    public async Task GetFilteredRecipes_EmptySearchText()
    {
        var recipeResponsesFromAdd = await ArrangeTwoRecipes("Test", "Test1");

        LogRecipes("Expected", recipeResponsesFromAdd);

        var recipeResponsesFromGet =
            await _recipesService.GetFilteredRecipes(nameof(RecipeResponse.RecipeName), "");

        if (recipeResponsesFromGet != null)
        {
            LogRecipes("Actual", recipeResponsesFromGet);

            foreach (var recipeResponseFromAdd in recipeResponsesFromAdd)
                if (recipeResponsesFromGet != null)
                    Assert.Contains(recipeResponseFromAdd, recipeResponsesFromGet);
        }
    }


    //First I will add few recipes; and then I'll search based on recipe name with some search string
    //It should return matching recipes
    [Fact]
    public async Task GetFilteredRecipes_SearchByRecipeName()
    {
        var recipeResponsesFromAdd = await ArrangeTwoRecipes("Italian Pizza", "American Pizza");

        LogRecipes("Expected", recipeResponsesFromAdd);

        var recipeResponsesFromGet =
            await _recipesService.GetFilteredRecipes(nameof(RecipeResponse.RecipeName), "");

        if (recipeResponsesFromGet != null)
        {
            LogRecipes("Actual", recipeResponsesFromGet);

            foreach (var recipeResponseFromAdd in recipeResponsesFromAdd)
                if (recipeResponseFromAdd.RecipeName != null &&
                    recipeResponseFromAdd.RecipeName.Contains("Pizza", StringComparison.InvariantCultureIgnoreCase) &&
                    recipeResponsesFromGet != null)
                    Assert.Contains(recipeResponseFromAdd, recipeResponsesFromGet);
        }
    }

    #endregion

    #region GetAllRecipes

    [Fact]
    public async Task GetAllRecipes_EmptyList()
    {
        var recipesList = await _recipesService.GetAllRecipes();
        if (recipesList != null) Assert.Empty(recipesList);
    }

    [Fact]
    public async Task GetAllRecipes_ValidList()
    {
        var recipeResponsesFromAdd = await ArrangeTwoRecipes("Italian Pizza", "American Pizza");

        LogRecipes("Expected", recipeResponsesFromAdd);
        var recipeResponsesFromGet = await _recipesService.GetAllRecipes();

        if (recipeResponsesFromGet != null)
        {
            LogRecipes("Actual", recipeResponsesFromGet);

            foreach (var recipeResponseFromAdd in recipeResponsesFromAdd)
                if (recipeResponsesFromGet != null)
                    Assert.Contains(recipeResponseFromAdd, recipeResponsesFromGet);
        }
    }

    #endregion

    #region GetRecipeById

    //If we supply null as RecipeId, it should return null as RecipeResponse
    [Fact]
    public async Task GetRecipeById_RecipeIdIsNull()
    {
        Guid? recipeId = null;

        var recipeResponse = await _recipesService.GetRecipeByRecipeId(recipeId);

        Assert.Null(recipeResponse);
    }

    //If we supply valid recipe id, it should return the valid recipe details as RecipeResponse object
    [Fact]
    public async Task GetRecipeById_RecipeIdIsValid()
    {
        var countryAddRequest = new CountryAddRequest { CountryName = "Poland" };
        var countryResponse = await _countriesService.AddCountry(countryAddRequest);

        var recipeAddRequest = new RecipeAddRequest
        {
            RecipeName = "Test",
            AuthorMail = "test@gmail.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            IsVegetarian = false
        };

        var recipeResponseFromAdd = await _recipesService.AddRecipe(recipeAddRequest);
        var recipeResponseFromGet = await _recipesService.GetRecipeByRecipeId(recipeResponseFromAdd?.RecipeId);

        Assert.Equal(recipeResponseFromAdd, recipeResponseFromGet);
    }

    #endregion

    #region AddRecipe

    [Fact]
    public async Task AddRecipe_RecipeIsNull()
    {
        //Arrange
        RecipeAddRequest? recipeAddRequest = null;
        //Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            //Act
            await _recipesService.AddRecipe(recipeAddRequest);
        });
    }

    [Fact]
    public async Task AddRecipe_RecipeNameIsNull()
    {
        var recipeAddRequest = new RecipeAddRequest { RecipeName = null };
        await Assert.ThrowsAsync<ArgumentException>(async () => { await _recipesService.AddRecipe(recipeAddRequest); });
    }


    [Fact]
    public async Task AddRecipe_RecipeIsValid()
    {
        var recipeAddRequest = new RecipeAddRequest
        {
            RecipeName = "Test",
            AuthorMail = "test@gmail.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = Guid.NewGuid(),
            Instructions = "Boil it",
            IsVegetarian = true,
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US"))
        };

        var recipeResponse = await _recipesService.AddRecipe(recipeAddRequest);
        var recipeResponseList = await _recipesService.GetAllRecipes();

        Assert.True(recipeResponse?.RecipeId != Guid.Empty);
        if (recipeResponseList != null) Assert.Contains(recipeResponse, recipeResponseList);
    }

    #endregion

    #region UpdateRecipe

    //When RecipeUpdateRequest is supplied as null, it should throw ArgumentNullException
    [Fact]
    public async Task UpdateRecipe_RecipeIsNull()
    {
        RecipeUpdateRequest? recipeUpdateRequest = null;

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _recipesService.UpdateRecipe(recipeUpdateRequest);
        });
    }


    //When supplied id is invalid it should throw ArgumentException
    [Fact]
    public async Task UpdateRecipe_InvalidRecipeId()
    {
        var recipeUpdateRequest = new RecipeUpdateRequest { RecipeId = Guid.NewGuid() };
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _recipesService.UpdateRecipe(recipeUpdateRequest);
        });
    }

    //When supplied Recipe name is null it should throw ArgumentException
    [Fact]
    public async Task UpdateRecipe_RecipeNameIsNull()
    {
        var countryAddRequest = new CountryAddRequest { CountryName = "Poland" };
        var countryResponseFromAdd = await _countriesService.AddCountry(countryAddRequest);

        var recipeAddRequest = new RecipeAddRequest
        {
            RecipeName = "Kebab",
            AuthorMail = "test@gmail.com",
            Difficulty = DifficultyOptions.Expert,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            IsVegetarian = false,
            CountryId = countryResponseFromAdd.CountryId
        };
        var recipeResponseFromAdd = await _recipesService.AddRecipe(recipeAddRequest);

        var recipeUpdateRequest = recipeResponseFromAdd?.ToRecipeUpdateRequest();
        recipeUpdateRequest?.RecipeName = null;

        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await _recipesService.UpdateRecipe(recipeUpdateRequest)
        );


        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _recipesService.UpdateRecipe(recipeUpdateRequest);
        });
    }

    //First, add a new recipe and try to update the recipe name and author mail
    [Fact]
    public async Task UpdateRecipe_RecipeIsValid()
    {
        //Arrange 
        var countryAddRequest = new CountryAddRequest { CountryName = "Poland" };
        var countryResponseFromAdd = await _countriesService.AddCountry(countryAddRequest);

        var recipeAddRequest = new RecipeAddRequest
        {
            RecipeName = "Kielbasa",
            AuthorMail = "test@gmail.com",
            CountryId = countryResponseFromAdd.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            Difficulty = DifficultyOptions.Normal,
            IsVegetarian = false
        };
        var recipeResponseFromAdd = await _recipesService.AddRecipe(recipeAddRequest);
        var recipeUpdateRequest = recipeResponseFromAdd?.ToRecipeUpdateRequest();

        recipeUpdateRequest?.RecipeName = "Berlinki";
        recipeUpdateRequest?.AuthorMail = "jakub@gmail.com";

        var recipeResponseFromUpdate = await _recipesService.UpdateRecipe(recipeUpdateRequest);
        var recipeResponseFromGetId = await _recipesService.GetRecipeByRecipeId(recipeResponseFromUpdate?.RecipeId);

        Assert.Equal(recipeResponseFromUpdate, recipeResponseFromGetId);
    }

    #endregion

    #region DeleteRecipe

    //If supplied RecipeId is valid, it should return false
    [Fact]
    public async Task DeleteRecipe_ValidRecipeId()
    {
        var countryAddRequest = new CountryAddRequest { CountryName = "Poland" };
        var countryResponseFromAdd = await _countriesService.AddCountry(countryAddRequest);

        var recipeAddRequest = new RecipeAddRequest
        {
            RecipeName = "Kielbasa",
            AuthorMail = "test@gmail.com",
            CountryId = countryResponseFromAdd.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            Difficulty = DifficultyOptions.Normal,
            IsVegetarian = false
        };
        var recipeResponse = await _recipesService.AddRecipe(recipeAddRequest);

        var isDeleted = await _recipesService.DeleteRecipe(recipeResponse?.RecipeId);
        Assert.True(isDeleted);
    }

    //If supplied RecipeId is invalid, it should return false
    [Fact]
    public async Task DeleteRecipe_InvalidRecipeId()
    {
        var isDeleted = await _recipesService.DeleteRecipe(Guid.NewGuid());
        Assert.False(isDeleted);
    }

    #endregion

    #region Helpers

    private async Task<List<RecipeResponse>> ArrangeTwoRecipes(string recipeName1, string recipeName2)
    {
        var countryAddRequest1 = new CountryAddRequest { CountryName = "Poland" };
        var countryAddRequest2 = new CountryAddRequest { CountryName = "Japan" };

        var countryResponse1 = await _countriesService.AddCountry(countryAddRequest1);
        var countryResponse2 = await _countriesService.AddCountry(countryAddRequest2);

        var recipesAddRequest1 = new RecipeAddRequest
        {
            RecipeName = recipeName1,
            AuthorMail = "test@gmail.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse1.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            IsVegetarian = false
        };
        var recipesAddRequest2 = new RecipeAddRequest
        {
            RecipeName = recipeName2,
            AuthorMail = "test@interia.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse2.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-30", new CultureInfo("en-US")),
            IsVegetarian = true
        };

        var recipeAddRequestList = new List<RecipeAddRequest> { recipesAddRequest1, recipesAddRequest2 };
        var recipeResponses = new List<RecipeResponse>();
        foreach (var recipeAddRequest in recipeAddRequestList)
        {
            var recipeResponse = await _recipesService.AddRecipe(recipeAddRequest);
            if (recipeResponse != null)
                recipeResponses.Add(recipeResponse);
        }

        return recipeResponses;
    }

    private void LogRecipes(string label, IEnumerable<RecipeResponse> recipes)
    {
        _testOutputHelper.WriteLine($"{label}: ");
        foreach (var recipe in recipes)
            _testOutputHelper.WriteLine(recipe.ToString());
    }

    #endregion
}