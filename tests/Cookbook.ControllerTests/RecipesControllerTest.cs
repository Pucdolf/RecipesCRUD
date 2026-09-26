using AutoFixture;
using Cookbook.Core.DTO;
using Cookbook.Core.Enums;
using Cookbook.Core.ServiceContracts;
using Cookbook.UI.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace Cookbook.ControllerTests;

//TODO Create more tests for RecipesController and CountryController
public class RecipesControllerTest
{
    private readonly ICountriesService _countriesService;
    private readonly Mock<ICountriesService> _countriesServiceMock;
    private readonly IFixture _fixture;
    private readonly ILogger<RecipesController> _logger;
    private readonly IRecipesAdderService _recipesAdderService;
    private readonly Mock<IRecipesAdderService> _recipesAdderServiceMock;
    private readonly IRecipesDeleterService _recipesDeleterService;
    private readonly Mock<IRecipesDeleterService> _recipesDeleterServiceMock;
    private readonly IRecipesGetterService _recipesGetterService;
    private readonly Mock<IRecipesGetterService> _recipesGetterServiceMock;
    private readonly IRecipesSorterService _recipesSorterService;
    private readonly Mock<IRecipesSorterService> _recipesSorterServiceMock;
    private readonly IRecipesUpdaterService _recipesUpdaterService;
    private readonly Mock<IRecipesUpdaterService> _recipesUpdaterServiceMock;

    public RecipesControllerTest()
    {
        _fixture = new Fixture();
        _recipesGetterServiceMock = new Mock<IRecipesGetterService>();
        _recipesGetterService = _recipesGetterServiceMock.Object;
        _recipesAdderServiceMock = new Mock<IRecipesAdderService>();
        _recipesAdderService = _recipesAdderServiceMock.Object;
        _recipesUpdaterServiceMock = new Mock<IRecipesUpdaterService>();
        _recipesUpdaterService = _recipesUpdaterServiceMock.Object;
        _recipesDeleterServiceMock = new Mock<IRecipesDeleterService>();
        _recipesDeleterService = _recipesDeleterServiceMock.Object;
        _recipesSorterServiceMock = new Mock<IRecipesSorterService>();
        _recipesSorterService = _recipesSorterServiceMock.Object;
        _countriesServiceMock = new Mock<ICountriesService>();
        _countriesService = _countriesServiceMock.Object;
        _logger = new Mock<ILogger<RecipesController>>().Object;
    }

    private RecipesController CreateController()
    {
        return new RecipesController(
            _recipesGetterService,
            _recipesAdderService,
            _recipesUpdaterService,
            _recipesDeleterService,
            _recipesSorterService,
            _countriesService,
            _logger);
    }

    #region Index

    [Fact]
    public async Task Index_ShouldReturnIndexViewWithRecipesList()
    {
        //Arrange
        var recipeResponses = _fixture.Create<List<RecipeResponse>>();
        var recipesController = CreateController();
        _recipesGetterServiceMock.Setup(t =>
                t.GetFilteredRecipes(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(recipeResponses);

        _recipesSorterServiceMock.Setup(t =>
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
        var recipesController = CreateController();

        _countriesServiceMock.Setup(t => t.GetAllCountries()).ReturnsAsync(countries);
        _recipesAdderServiceMock.Setup(t =>
            t.AddRecipe(It.IsAny<RecipeAddRequest>())).ReturnsAsync(recipeResponse);

        //Act
        var actionResult = await recipesController.Create(recipeAddRequest);

        //Assert
        var viewResult = Assert.IsType<RedirectToActionResult>(actionResult);
        viewResult.ActionName.Should().Be("Index");
    }

    #endregion
}