using FluentAssertions;

namespace CRUD.Tests;

public class RecipesControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public RecipesControllerIntegrationTest(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    #region Index

    [Fact]
    public async Task Index_ToReturnView()
    {
        //Act
        var response = await _client.GetAsync("/Recipes/Index");
        //Assert
        response.Should().BeSuccessful();
    }

    #endregion
}