using CRUD.Contracts;
using CRUD.ServicesContracts.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers;

[Route("[controller]")]
public class RecipesController : Controller
{
    private readonly IRecipesService _recipesService;

    public RecipesController(IRecipesService recipesService)
    {
        _recipesService = recipesService;
    }

    [HttpGet]
    [Route("index")]
    [Route("/")]
    public ActionResult Index(string? searchBy, string? searchString)
    {
        ViewBag.SearchFields = new Dictionary<string, string>
        {
            [nameof(RecipeResponse.RecipeName)] = "Recipe Name",
            [nameof(RecipeResponse.AuthorMail)] = "Author Mail",
            [nameof(RecipeResponse.PublishedOn)] = "Published On",
            [nameof(RecipeResponse.Difficulty)] = "Difficulty",
            [nameof(RecipeResponse.CountryName)] = "Country",
            [nameof(RecipeResponse.Instructions)] = "Instructions"
        };
        var recipes =
            _recipesService.GetFilteredRecipes(searchBy!, searchString);

        ViewBag.CurrentSearchBy = searchBy;
        ViewBag.CurrentSearchString = searchString;

        return View(recipes);
    }
}