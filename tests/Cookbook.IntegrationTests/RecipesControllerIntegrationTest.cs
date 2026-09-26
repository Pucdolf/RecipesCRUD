using Fizzler.Systems.HtmlAgilityPack;
using FluentAssertions;
using HtmlAgilityPack;

namespace Cookbook.IntegrationTests;

//TODO Integration tests for the rest of routes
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

        var responseBody = await response.Content.ReadAsStringAsync();
        var html = new HtmlDocument();
        html.LoadHtml(responseBody);

        var document = html.DocumentNode;
        document.QuerySelectorAll("table.recipes").Should().NotBeNull();
    }

    #endregion
}