using System.Linq.Expressions;
using AutoFixture;
using Cookbook.Core.Domain.Entities;
using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Core.DTO;
using Cookbook.Core.Enums;
using Cookbook.Core.ServiceContracts;
using Cookbook.Core.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Serilog;
using Xunit.Abstractions;

namespace Cookbook.ServiceTests;

public class RecipesServiceTest
{
    private readonly IFixture _fixture;
    private readonly IRecipesAdderService _recipesAdderService;
    private readonly IRecipesDeleterService _recipesDeleterService;
    private readonly IRecipesGetterService _recipesGetterService;
    private readonly IRecipesRepository _recipesRepository;
    private readonly Mock<IRecipesRepository> _recipesRepositoryMock;
    private readonly IRecipesSorterService _recipesSorterService;
    private readonly IRecipesUpdaterService _recipesUpdaterService;
    private readonly ITestOutputHelper _testOutputHelper;

    public RecipesServiceTest(ITestOutputHelper testOutputHelper)
    {
        _fixture = new Fixture();
        _testOutputHelper = testOutputHelper;

        _recipesRepositoryMock = new Mock<IRecipesRepository>();
        _recipesRepository = _recipesRepositoryMock.Object;
        var diagnosticContextMock = new Mock<IDiagnosticContext>();

        _recipesGetterService = new RecipesGetterService(
            _recipesRepository,
            new Mock<ILogger<RecipesGetterService>>().Object,
            diagnosticContextMock.Object);
        _recipesAdderService = new RecipesAdderService(
            _recipesRepository,
            new Mock<ILogger<RecipesAdderService>>().Object,
            diagnosticContextMock.Object);
        _recipesUpdaterService = new RecipesUpdaterService(
            _recipesRepository,
            new Mock<ILogger<RecipesUpdaterService>>().Object,
            diagnosticContextMock.Object);
        _recipesDeleterService = new RecipesDeleterService(
            _recipesRepository,
            new Mock<ILogger<RecipesDeleterService>>().Object,
            diagnosticContextMock.Object);
        _recipesSorterService = new RecipesSorterService(
            _recipesRepository,
            new Mock<ILogger<RecipesSorterService>>().Object,
            diagnosticContextMock.Object);

        // var countriesInitialData = new List<Country>();
        // var recipesInitialData = new List<Recipe>();
        // var dbContextMock = new DbContextMock<AppDbContext>(new DbContextOptionsBuilder<AppDbContext>().Options);
        // var dbContext = dbContextMock.Object;
        // dbContextMock.CreateDbSetMock(t => t.Countries, countriesInitialData);
        // dbContextMock.CreateDbSetMock(t => t.Recipes, recipesInitialData);
    }


    #region GetSortedRecipes

    //When we sort based on RecipeName in Desc, it should return recipes list in descending on RecipeName
    [Fact]
    public async Task GetSortedRecipes_SearchByName_ToBeInDescendingOrder()
    {
        var recipes = await ArrangeRecipes("Italian Pizza", "American Pizza");
        var recipeResponsesExpected = recipes.Select(recipe => recipe.ToRecipeResponse()).ToList();

        LogRecipes("Expected", recipeResponsesExpected);
        _recipesRepositoryMock.Setup(t => t.GetAllRecipes()).ReturnsAsync(recipes);
        var allRecipes = await _recipesGetterService.GetAllRecipes();

        if (allRecipes != null)
        {
            var recipeResponsesFromGet =
                await _recipesSorterService.GetSortedRecipes(
                    allRecipes, nameof(RecipeResponse.RecipeName), SortOrderOptions.Desc);

            if (recipeResponsesFromGet != null)
            {
                LogRecipes("Actual", recipeResponsesFromGet);
                recipeResponsesFromGet.Should().BeInDescendingOrder(t => t.RecipeName);
            }
        }
    }

    #endregion

    #region GetFilteredRecipes

    //If the search text is empty and search by is "RecipeName", it should return all recipes
    [Fact]
    public async Task GetFilteredRecipes_EmptySearchText_ToBeSuccessful()
    {
        var recipes = await ArrangeRecipes("Test", "Test1");
        var recipesResponsesExpected = recipes.Select(recipe => recipe.ToRecipeResponse()).ToList();
        LogRecipes("Expected", recipesResponsesExpected);
        _recipesRepositoryMock.Setup(t =>
            t.GetFilteredRecipes(It.IsAny<Expression<Func<Recipe, bool>>>())).ReturnsAsync(recipes);
        var recipeResponsesFromGet =
            await _recipesGetterService.GetFilteredRecipes(nameof(RecipeResponse.RecipeName), "st");

        if (recipeResponsesFromGet != null)
        {
            LogRecipes("Actual", recipeResponsesFromGet);
            recipeResponsesFromGet.Should().BeEquivalentTo(recipesResponsesExpected);
        }
    }


    //First I will add few recipes; and then I'll search based on recipe name with some search string
    //It should return matching recipes
    [Fact]
    public async Task GetFilteredRecipes_SearchByRecipeName_ToBeSuccessful()
    {
        var recipes = await ArrangeRecipes("Italian Pizza", "American Pizza");
        var recipeResponsesExpected = recipes.Select(recipe => recipe.ToRecipeResponse()).ToList();

        LogRecipes("Expected", recipeResponsesExpected);
        _recipesRepositoryMock.Setup(t =>
            t.GetFilteredRecipes(It.IsAny<Expression<Func<Recipe, bool>>>())).ReturnsAsync(recipes);
        var recipeResponsesFromGet =
            await _recipesGetterService.GetFilteredRecipes(nameof(RecipeResponse.RecipeName), "");

        if (recipeResponsesFromGet != null)
        {
            LogRecipes("Actual", recipeResponsesFromGet);
            recipeResponsesFromGet.Should().OnlyContain(t =>
                t.RecipeName != null && t.RecipeName.Contains("Pizza", StringComparison.OrdinalIgnoreCase));
        }
    }

    #endregion

    #region GetAllRecipes

    [Fact]
    public async Task GetAllRecipes_ToBeEmptyList()
    {
        _recipesRepositoryMock.Setup(t => t.GetAllRecipes()).ReturnsAsync(new List<Recipe>());
        var recipesList = await _recipesGetterService.GetAllRecipes();
        recipesList.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllRecipes_ValidList_ToBeSuccessful()
    {
        var recipes = await ArrangeRecipes("Italian Pizza", "American Pizza");
        var recipeResponsesExpected = recipes.Select(recipe => recipe.ToRecipeResponse()).ToList();

        LogRecipes("Expected", recipeResponsesExpected);
        _recipesRepositoryMock.Setup(temp => temp.GetAllRecipes()).ReturnsAsync(recipes);
        var recipeResponsesFromGet = await _recipesGetterService.GetAllRecipes();

        if (recipeResponsesFromGet != null)
        {
            LogRecipes("Actual", recipeResponsesFromGet);
            recipeResponsesFromGet.Should().BeEquivalentTo(recipeResponsesExpected);
        }
    }

    #endregion

    #region GetRecipeById

    //If we supply null as RecipeId, it should return null as RecipeResponse
    [Fact]
    public async Task GetRecipeById_RecipeIdIsNull_ToBeNull()
    {
        Guid? recipeId = null;

        var recipeResponse = await _recipesGetterService.GetRecipeByRecipeId(recipeId);
        recipeResponse.Should().BeNull();
    }

    //If we supply valid recipe id, it should return the valid recipe details as RecipeResponse object
    [Fact]
    public async Task GetRecipeById_RecipeIdIsValid_ToBeSuccessful()
    {
        var recipe = _fixture.Build<Recipe>()
            .With(t => t.AuthorMail, "test@gmail.com")
            .With(temp => temp.Country, null as Country)
            .Create();
        var recipeResponseExpected = recipe.ToRecipeResponse();

        _recipesRepositoryMock.Setup(temp => temp.GetRecipeById(It.IsAny<Guid>())).ReturnsAsync(recipe);
        var recipeResponseFromGet = await _recipesGetterService.GetRecipeByRecipeId(recipe.RecipeId);

        recipeResponseFromGet.Should().BeEquivalentTo(recipeResponseExpected);
    }

    #endregion

    #region AddRecipe

    [Fact]
    public async Task AddRecipe_RecipeIsNull_ToBeArgumentNullException()
    {
        //Arrange
        RecipeAddRequest? recipeAddRequest = null;

        //Assert
        var action = async () =>
        {
            //Act
            await _recipesAdderService.AddRecipe(recipeAddRequest);
        };
        await action.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task AddRecipe_RecipeNameIsNull_ToBeArgumentException()
    {
        var recipeAddRequest = _fixture.Build<RecipeAddRequest>()
            .With(t => t.RecipeName, null as string)
            .Create();

        var action = async () => { await _recipesAdderService.AddRecipe(recipeAddRequest); };
        await action.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task AddRecipe_FullRecipeDetails_ToBeSuccessful()
    {
        //Arrange
        var recipeAddRequest = _fixture.Build<RecipeAddRequest>()
            .With(t => t.AuthorMail, "test@gmail.com")
            .Create();
        var recipe = recipeAddRequest.ToRecipe();
        var recipeResponseExpected = recipe.ToRecipeResponse();
        _recipesRepositoryMock.Setup(temp => temp.AddRecipe(It.IsAny<Recipe>())).ReturnsAsync(recipe);

        //Act
        var recipeResponse = await _recipesAdderService.AddRecipe(recipeAddRequest);
        recipeResponseExpected.RecipeId = recipeResponse!.RecipeId;

        //Assert
        recipeResponse.RecipeId.Should().NotBe(Guid.Empty);
        recipeResponse.Should().Be(recipeResponseExpected);
    }

    #endregion

    #region UpdateRecipe

    //When RecipeUpdateRequest is supplied as null, it should throw ArgumentNullException
    [Fact]
    public async Task UpdateRecipe_RecipeIsNull_ToBeArgumentNullException()
    {
        RecipeUpdateRequest? recipeUpdateRequest = null;
        var action = async () => { await _recipesUpdaterService.UpdateRecipe(recipeUpdateRequest); };
        await action.Should().ThrowAsync<ArgumentNullException>();
    }


    //When supplied id is invalid it should throw ArgumentException
    [Fact]
    public async Task UpdateRecipe_InvalidRecipeId_ToBeArgumentException()
    {
        var recipeUpdateRequest = _fixture.Build<RecipeUpdateRequest>()
            .With(t => t.RecipeId, Guid.NewGuid())
            .With(t => t.AuthorMail, "test@gmail.com")
            .Create();

        _recipesRepositoryMock.Setup(t => t.GetRecipeById(It.IsAny<Guid>())).ReturnsAsync(null as Recipe);
        var action = async () => { await _recipesUpdaterService.UpdateRecipe(recipeUpdateRequest); };
        await action.Should().ThrowAsync<ArgumentException>();
    }

    //When supplied Recipe name is null it should throw ArgumentException
    [Fact]
    public async Task UpdateRecipe_RecipeNameIsNull_ToBeArgumentException()
    {
        var recipe = _fixture.Build<Recipe>()
            .With(t => t.AuthorMail, null as string)
            .With(t => t.AuthorMail, "test@gmail.com")
            .With(t => t.Country, null as Country)
            .With(t => t.Difficulty, nameof(DifficultyOptions.Easy))
            .Create();
        var recipeResponse = recipe.ToRecipeResponse();
        var recipeUpdateRequest = recipeResponse.ToRecipeUpdateRequest();

        var action = async () => { await _recipesUpdaterService.UpdateRecipe(recipeUpdateRequest); };
        await action.Should().ThrowAsync<ArgumentException>();
    }

    //First, add a new recipe and try to update the recipe name and author mail
    [Fact]
    public async Task UpdateRecipe_RecipeIsValid_ToBeSuccessful()
    {
        //Arrange 
        var recipe = _fixture.Build<Recipe>()
            .With(t => t.Country, null as Country)
            .With(t => t.AuthorMail, "test@gmail.com")
            .With(t => t.Difficulty, nameof(DifficultyOptions.Easy))
            .Create();
        var recipeResponseExpected = recipe.ToRecipeResponse();
        var recipeUpdateRequest = recipeResponseExpected.ToRecipeUpdateRequest();

        _recipesRepositoryMock.Setup(t => t.UpdateRecipe(It.IsAny<Recipe>())).ReturnsAsync(recipe);
        _recipesRepositoryMock.Setup(t => t.GetRecipeById(It.IsAny<Guid>())).ReturnsAsync(recipe);
        var recipeResponseFromUpdate = await _recipesUpdaterService.UpdateRecipe(recipeUpdateRequest);
        recipeResponseFromUpdate.Should().BeEquivalentTo(recipeResponseExpected);
    }

    #endregion

    #region DeleteRecipe

    //If supplied RecipeId is valid, it should return false
    [Fact]
    public async Task DeleteRecipe_ValidRecipeId_ToBeSuccessful()
    {
        var recipe = _fixture.Build<Recipe>()
            .With(t => t.Country, null as Country)
            .With(t => t.AuthorMail, "test@gmail.com")
            .With(t => t.Difficulty, nameof(DifficultyOptions.Easy))
            .Create();
        _recipesRepositoryMock.Setup(t => t.DeleteRecipeById(It.IsAny<Guid>())).ReturnsAsync(true);
        _recipesRepositoryMock.Setup(t => t.GetRecipeById(It.IsAny<Guid>())).ReturnsAsync(recipe);
        var isDeleted = await _recipesDeleterService.DeleteRecipe(recipe.RecipeId);
        isDeleted.Should().BeTrue();
    }

    //If supplied RecipeId is invalid, it should return false
    [Fact]
    public async Task DeleteRecipe_InvalidRecipeId_ToBeFalse()
    {
        _recipesRepositoryMock.Setup(t => t.GetRecipeById(It.IsAny<Guid>())).ReturnsAsync(null as Recipe);
        var isDeleted = await _recipesDeleterService.DeleteRecipe(Guid.NewGuid());
        isDeleted.Should().BeFalse();
    }

    #endregion

    #region Helpers

    private async Task<List<Recipe>> ArrangeRecipes(string recipeName1, string recipeName2)
    {
        // var countryAddRequest1 = _fixture.Create<CountryAddRequest>();
        // var countryAddRequest2 = _fixture.Create<CountryAddRequest>();
        //
        // var countryResponse1 = await _countriesService.AddCountry(countryAddRequest1);
        // var countryResponse2 = await _countriesService.AddCountry(countryAddRequest2);

        var recipes = new List<Recipe>
        {
            _fixture.Build<Recipe>()
                .With(t => t.RecipeName, recipeName1)
                .With(t => t.AuthorMail, "test@gmail.com")
                .With(t => t.Country, null as Country)
                .Create(),
            _fixture.Build<Recipe>()
                .With(t => t.RecipeName, recipeName2)
                .With(t => t.AuthorMail, "test@interia.pl")
                .With(t => t.Country, null as Country)
                .Create()
        };
        return recipes;
    }

    private void LogRecipes(string label, IEnumerable<RecipeResponse> recipes)
    {
        _testOutputHelper.WriteLine($"{label}: ");
        foreach (var recipe in recipes)
            _testOutputHelper.WriteLine(recipe.ToString());
    }

    #endregion
}