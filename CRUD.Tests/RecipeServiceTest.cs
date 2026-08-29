using System.Globalization;
using CRUD.Contracts;
using CRUD.Contracts.Enums;
using CRUD.Services;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;

namespace CRUD.Tests;

public class RecipeServiceTest
{
    private readonly ICountriesService _countriesService = new CountriesService();
    private readonly IRecipesService _recipesService = new RecipeService();

    #region GetAllRecipes

    [Fact]
    public void GetAllRecipes_EmptyList()
    {
        var recipesList = _recipesService.GetAllRecipes();
        Assert.Empty(recipesList);
    }

    [Fact]
    public void GetAllRecipes_ValidList()
    {
        var countryAddRequest1 = new CountryAddRequest { CountryName = "Poland" };
        var countryAddRequest2 = new CountryAddRequest { CountryName = "Japan" };

        var countryResponse1 = _countriesService.AddCountry(countryAddRequest1);
        var countryResponse2 = _countriesService.AddCountry(countryAddRequest2);

        var recipesAddRequest1 = new RecipeAddRequest
        {
            RecipeName = "Test",
            AuthorMail = "test@gmail.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse1.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            IsVegetarian = false
        };
        var recipesAddRequest2 = new RecipeAddRequest
        {
            RecipeName = "Test1",
            AuthorMail = "test@interia.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse2.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-30", new CultureInfo("en-US")),
            IsVegetarian = true
        };

        var recipeResponseFromAdd1 = _recipesService.AddRecipe(recipesAddRequest1);
        var recipeResponseFromAdd2 = _recipesService.AddRecipe(recipesAddRequest2);

        var recipeResponses = _recipesService.GetAllRecipes();

        if (recipeResponses is not null)
        {
            Assert.Contains(recipeResponseFromAdd1, recipeResponses);
            Assert.Contains(recipeResponseFromAdd2, recipeResponses);
        }
    }

    #endregion


    #region GetRecipeById

    //If we supply null as RecipeId, it should return null as RecipeResponse
    [Fact]
    public void GetRecipeById_RecipeIdIsNull()
    {
        Guid? recipeId = null;

        var recipeResponse = _recipesService.GetRecipeByRecipeId(recipeId);

        Assert.Null(recipeResponse);
    }

    //If we supply valid recipe id, it should return the valid person details as RecipeResponse object
    [Fact]
    public void GetRecipeById_RecipeIdIsValid()
    {
        var countryAddRequest = new CountryAddRequest { CountryName = "Poland" };
        var countryResponse = _countriesService.AddCountry(countryAddRequest);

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

        var recipeResponseFromAdd = _recipesService.AddRecipe(recipeAddRequest);
        var recipeResponseFromGet = _recipesService.GetRecipeByRecipeId(recipeResponseFromAdd?.RecipeId);

        Assert.Equal(recipeResponseFromAdd, recipeResponseFromGet);
    }

    #endregion

    #region AddRecipe

    [Fact]
    public void AddRecipe_RecipeIsNull()
    {
        //Arrange
        RecipeAddRequest? recipeAddRequest = null;
        //Assert
        Assert.Throws<ArgumentNullException>(() =>
        {
            //Act
            _recipesService.AddRecipe(recipeAddRequest);
        });
    }

    [Fact]
    public void AddRecipe_RecipeNameIsNull()
    {
        var recipeAddRequest = new RecipeAddRequest { RecipeName = null };
        Assert.Throws<ArgumentException>(() => { _recipesService.AddRecipe(recipeAddRequest); });
    }


    [Fact]
    public void AddRecipe_RecipeIsValid()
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

        var recipeResponse = _recipesService.AddRecipe(recipeAddRequest);
        var recipeResponseList = _recipesService.GetAllRecipes();

        Assert.True(recipeResponse?.RecipeId != Guid.Empty);
        if (recipeResponseList != null) Assert.Contains(recipeResponse, recipeResponseList);
    }

    #endregion
}