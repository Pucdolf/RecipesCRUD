using System.Globalization;
using CRUD.Contracts;
using CRUD.Contracts.Enums;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;

namespace CRUD.Tests;

public class RecipeServiceTest
{
    private readonly IRecipesService _recipesService;

    public RecipeServiceTest()
    {
        _recipesService = new RecipeService();
    }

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
        RecipeAddRequest recipeAddRequest = new RecipeAddRequest() { RecipeName = null };
        Assert.Throws<ArgumentException>(() => { _recipesService.AddRecipe(recipeAddRequest); });
    }


    [Fact]
    public void AddRecipe_RecipeIsValid()
    {
        RecipeAddRequest recipeAddRequest = new RecipeAddRequest()
        {
            RecipeName = "Test",
            AuthorMail = "Test Mail",
            Difficulty = DifficultyOptions.Expert,
            CountryId = Guid.NewGuid(),
            Instructions = "Boil it",
            IsVegetarian = true,
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US"))
        };

        var recipeResponse = _recipesService.AddRecipe(recipeAddRequest);
        List<RecipeResponse>? recipeResponseList = _recipesService.GetAllRecipes();

        Assert.True(recipeResponse?.RecipeId != Guid.Empty);
        if (recipeResponseList != null) Assert.Contains(recipeResponse, recipeResponseList);
    }

    #endregion

    #region GetAll

    [Fact]
    public void GetAllRecipes()
    {
    }

    #endregion
}