using AutoFixture;
using CRUD.Api.Controllers;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace CRUD.Tests;

//TODO Create more tests for RecipesController and CountryController
public class RecipesControllerTest
{
    private readonly ICountriesService _countriesService;
    private readonly Mock<ICountriesService> _countriesServiceMock;
    private readonly IFixture _fixture;
    private readonly ILogger<RecipesController> _logger;
    private readonly IRecipesService _recipesService;
    private readonly Mock<IRecipesService> _recipesServiceMock;

    public RecipesControllerTest()
    {
        _fixture = new Fixture();
        _recipesServiceMock = new Mock<IRecipesService>();
        _recipesService = _recipesServiceMock.Object;
        _countriesServiceMock = new Mock<ICountriesService>();
        _countriesService = _countriesServiceMock.Object;
        _logger = new Mock<ILogger<RecipesController>>().Object;
    }

    #region Index

    [Fact]
    public async Task Index_ShouldReturnIndexViewWithRecipesList()
    {
        //Arrange
        var recipeResponses = _fixture.Create<List<RecipeResponse>>();
        var recipesController = new RecipesController(_recipesService, _countriesService, _logger);
        _recipesServiceMock.Setup(t =>
                t.GetFilteredRecipes(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(recipeResponses);

        _recipesServiceMock.Setup(t =>
                t.GetSortedRecipes(
                    It.IsAny<List<RecipeResponse>>(),
                    It.IsAny<string>(),
                    It.IsAny<SortOrderOptions>()))
            .ReturnsAsync(recipeResponses);
        //Act

        var actionResult = await recipesController.Index(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<SortOrderOptions>());

        //Assert
        var viewResult = Assert.IsType<ViewResult>(actionResult);
        viewResult.ViewData.Model.Should().BeAssignableTo<IEnumerable<RecipeResponse>>();
        viewResult.ViewData.Model.Should().Be(recipeResponses);
    }

    #endregion

    #region Create

    [Fact]
    public async Task Create_IfNoModelErrors_ShouldRedirectToIndex()
    {
        //Arrange
        var recipeAddRequest = _fixture.Create<RecipeAddRequest>();
        var recipeResponse = _fixture.Create<RecipeResponse>();
        var countries = _fixture.Create<List<CountryResponse>>();
        var recipesController = new RecipesController(_recipesService, _countriesService, _logger);

        _countriesServiceMock.Setup(t => t.GetAllCountries()).ReturnsAsync(countries);
        _recipesServiceMock.Setup(t =>
            t.AddRecipe(It.IsAny<RecipeAddRequest>())).ReturnsAsync(recipeResponse);

        //Act
        var actionResult = await recipesController.Create(recipeAddRequest);

        //Assert
        var viewResult = Assert.IsType<RedirectToActionResult>(actionResult);
        viewResult.ActionName.Should().Be("Index");
    }


    [Fact]
    public async Task Create_ShouldReturnCreateView()
    {
        //Arrange
        var recipeAddRequest = _fixture.Create<RecipeAddRequest>();
        var recipeResponse = _fixture.Create<RecipeResponse>();
        var countries = _fixture.Create<List<CountryResponse>>();
        var recipesController = new RecipesController(_recipesService, _countriesService, _logger);

        _countriesServiceMock.Setup(t => t.GetAllCountries()).ReturnsAsync(countries);
        _recipesServiceMock.Setup(t =>
            t.AddRecipe(It.IsAny<RecipeAddRequest>())).ReturnsAsync(recipeResponse);

        recipesController.ModelState.AddModelError("RecipeName", "Recipe Name can't be blank");

        //Act
        var actionResult = await recipesController.Create(recipeAddRequest);

        //Assert
        var viewResult = Assert.IsType<ViewResult>(actionResult);
        viewResult.ViewData.Model.Should().BeAssignableTo<RecipeAddRequest>();
        viewResult.ViewData.Model.Should().Be(recipeAddRequest);
    }

    #endregion
}