using System.Globalization;
using CRUD.Contracts;
using CRUD.Services;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using Xunit.Abstractions;

namespace CRUD.Tests;

public class RecipeServiceTest(ITestOutputHelper testOutputHelper)
{
    private readonly ICountriesService _countriesService = new CountriesService();
    private readonly IRecipesService _recipesService = new RecipeService();

    #region GetSortedRecipes

    //When we sort based on PersonName in Desc, it should return recipes list in descending on RecipeName
    [Fact]
    public void GetSortedRecipes_SearchByName()
    {
        var countryAddRequest1 = new CountryAddRequest { CountryName = "Poland" };
        var countryAddRequest2 = new CountryAddRequest { CountryName = "Japan" };

        var countryResponse1 = _countriesService.AddCountry(countryAddRequest1);
        var countryResponse2 = _countriesService.AddCountry(countryAddRequest2);

        var recipesAddRequest1 = new RecipeAddRequest
        {
            RecipeName = "Italian Pizza",
            AuthorMail = "test@gmail.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse1.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            IsVegetarian = false
        };
        var recipesAddRequest2 = new RecipeAddRequest
        {
            RecipeName = "American Pizza",
            AuthorMail = "test@interia.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse2.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-30", new CultureInfo("en-US")),
            IsVegetarian = true
        };

        var recipeAddRequestList = new List<RecipeAddRequest> { recipesAddRequest1, recipesAddRequest2 };
        var recipeResponsesFromAdd = new List<RecipeResponse>();

        foreach (var recipeRequest in recipeAddRequestList)
        {
            var recipeResponseFromAdd = _recipesService.AddRecipe(recipeRequest);
            if (recipeResponseFromAdd != null) recipeResponsesFromAdd.Add(recipeResponseFromAdd);
        }

        testOutputHelper.WriteLine("Expected:");
        foreach (var recipeResponse in recipeResponsesFromAdd) testOutputHelper.WriteLine(recipeResponse.ToString());

        var allRecipes = _recipesService.GetAllRecipes();

        if (allRecipes != null)
        {
            var recipeResponsesFromGet =
                _recipesService.GetSortedRecipes(
                    allRecipes, nameof(RecipeResponse.RecipeName), SortOrderOptions.Desc);

            testOutputHelper.WriteLine("Actual:");
            if (recipeResponsesFromGet != null)
            {
                foreach (var recipeResponse in recipeResponsesFromGet)
                    testOutputHelper.WriteLine(recipeResponse.ToString());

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
    public void GetFilteredRecipes_EmptySearchText()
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

        var recipeAddRequestList = new List<RecipeAddRequest> { recipesAddRequest1, recipesAddRequest2 };
        var recipeResponsesFromAdd = new List<RecipeResponse>();

        foreach (var recipeRequest in recipeAddRequestList)
        {
            var recipeResponseFromAdd = _recipesService.AddRecipe(recipeRequest);
            if (recipeResponseFromAdd != null) recipeResponsesFromAdd.Add(recipeResponseFromAdd);
        }

        testOutputHelper.WriteLine("Expected:");
        foreach (var recipeResponse in recipeResponsesFromAdd) testOutputHelper.WriteLine(recipeResponse.ToString());

        var recipeResponsesFromGet =
            _recipesService.GetFilteredRecipes(nameof(RecipeResponse.RecipeName), "");

        testOutputHelper.WriteLine("Actual:");
        if (recipeResponsesFromGet != null)
        {
            foreach (var recipeResponse in recipeResponsesFromGet)
                testOutputHelper.WriteLine(recipeResponse.ToString());

            foreach (var recipeResponseFromAdd in recipeResponsesFromAdd)
                if (recipeResponsesFromGet != null)
                    Assert.Contains(recipeResponseFromAdd, recipeResponsesFromGet);
        }
    }


    //First I will add few recipes; and then i'll search based on recipe name with some search string
    //It should return matching recipes
    [Fact]
    public void GetFilteredRecipes_SearchByRecipeName()
    {
        var countryAddRequest1 = new CountryAddRequest { CountryName = "Poland" };
        var countryAddRequest2 = new CountryAddRequest { CountryName = "Japan" };

        var countryResponse1 = _countriesService.AddCountry(countryAddRequest1);
        var countryResponse2 = _countriesService.AddCountry(countryAddRequest2);

        var recipesAddRequest1 = new RecipeAddRequest
        {
            RecipeName = "Italian Pizza",
            AuthorMail = "test@gmail.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse1.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-31", new CultureInfo("en-US")),
            IsVegetarian = false
        };
        var recipesAddRequest2 = new RecipeAddRequest
        {
            RecipeName = "American Pizza",
            AuthorMail = "test@interia.com",
            Difficulty = DifficultyOptions.Expert,
            CountryId = countryResponse2.CountryId,
            Instructions = "Boil it",
            PublishedOn = DateTime.Parse("2026-08-30", new CultureInfo("en-US")),
            IsVegetarian = true
        };

        var recipeAddRequestList = new List<RecipeAddRequest> { recipesAddRequest1, recipesAddRequest2 };
        var recipeResponsesFromAdd = new List<RecipeResponse>();

        foreach (var recipeRequest in recipeAddRequestList)
        {
            var recipeResponseFromAdd = _recipesService.AddRecipe(recipeRequest);
            if (recipeResponseFromAdd != null) recipeResponsesFromAdd.Add(recipeResponseFromAdd);
        }

        testOutputHelper.WriteLine("Expected:");
        foreach (var recipeResponse in recipeResponsesFromAdd) testOutputHelper.WriteLine(recipeResponse.ToString());

        var recipeResponsesFromGet =
            _recipesService.GetFilteredRecipes(nameof(RecipeResponse.RecipeName), "");

        testOutputHelper.WriteLine("Actual:");
        if (recipeResponsesFromGet != null)
        {
            foreach (var recipeResponse in recipeResponsesFromGet)
                testOutputHelper.WriteLine(recipeResponse.ToString());

            foreach (var recipeResponseFromAdd in recipeResponsesFromAdd)
                if (recipeResponseFromAdd.RecipeName != null &&
                    recipeResponseFromAdd.RecipeName.Contains("Pizza",
                        StringComparison.InvariantCultureIgnoreCase))
                    if (recipeResponsesFromGet != null)
                        Assert.Contains(recipeResponseFromAdd, recipeResponsesFromGet);
        }
    }

    #endregion

    #region GetAllRecipes

    [Fact]
    public void GetAllRecipes_EmptyList()
    {
        var recipesList = _recipesService.GetAllRecipes();
        if (recipesList != null) Assert.Empty(recipesList);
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

        var recipeAddRequestList = new List<RecipeAddRequest> { recipesAddRequest1, recipesAddRequest2 };
        var recipeResponsesFromAdd = new List<RecipeResponse>();

        foreach (var recipeRequest in recipeAddRequestList)
        {
            var recipeResponseFromAdd = _recipesService.AddRecipe(recipeRequest);
            if (recipeResponseFromAdd != null) recipeResponsesFromAdd.Add(recipeResponseFromAdd);
        }

        testOutputHelper.WriteLine("Expected:");
        foreach (var recipeResponse in recipeResponsesFromAdd) testOutputHelper.WriteLine(recipeResponse.ToString());
        var recipeResponsesFromGet = _recipesService.GetAllRecipes();

        testOutputHelper.WriteLine("Actual:");
        if (recipeResponsesFromGet != null)
        {
            foreach (var recipeResponse in recipeResponsesFromGet)
                testOutputHelper.WriteLine(recipeResponse.ToString());

            foreach (var recipeResponseFromAdd in recipeResponsesFromAdd)
                if (recipeResponsesFromGet != null)
                    Assert.Contains(recipeResponseFromAdd, recipeResponsesFromGet);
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