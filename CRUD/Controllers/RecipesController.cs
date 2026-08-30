using CRUD.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers;

[Controller]
public class RecipesController : Controller
{
    private readonly IRecipesService _recipesService;

    public RecipesController(IRecipesService recipesService)
    {
        _recipesService = recipesService;
    }

    [Route("recipes/index")]
    [Route("/")]
    public ActionResult Index()
    {
        var recipes = _recipesService.GetAllRecipes();
        return View(recipes);
    }
}