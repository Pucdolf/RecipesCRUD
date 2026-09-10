using CRUD.Contracts;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace CRUD.Api.Controllers;

[Route("[controller]")]
public class RecipesController : Controller
{
    private readonly ICountriesService _countriesService;
    private readonly IRecipesService _recipesService;

    public RecipesController(
        IRecipesService recipesService, ICountriesService countriesService)
    {
        _recipesService = recipesService;
        _countriesService = countriesService;
    }

    [HttpGet]
    [Route("[action]")]
    [Route("/")]
    public async Task<IActionResult> Index(
        string? searchBy,
        string? searchString,
        string? sortBy = nameof(RecipeResponse.RecipeName),
        SortOrderOptions sortOrder = SortOrderOptions.Asc)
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
            await _recipesService.GetFilteredRecipes(searchBy!, searchString);

        ViewBag.CurrentSearchBy = searchBy;
        ViewBag.CurrentSearchString = searchString;

        var sortedRecipes =
            await _recipesService.GetSortedRecipes(recipes!, sortBy!, sortOrder);
        ViewBag.CurrentSortBy = sortBy;
        ViewBag.CurrentSortOrder = sortOrder.ToString();

        return View(sortedRecipes);
    }

    [HttpGet]
    [Route("[action]")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Countries = (await _countriesService.GetAllCountries())
            .Select(country => new SelectListItem
            {
                Text = country.CountryName,
                Value = country.CountryId.ToString()
            });
        return View();
    }

    [HttpPost]
    [Route("[action]")]
    public async Task<IActionResult> Create(RecipeAddRequest recipeAddRequest)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Countries = (await _countriesService.GetAllCountries())
                .Select(country => new SelectListItem
                {
                    Text = country.CountryName,
                    Value = country.CountryId.ToString()
                });
            ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View(recipeAddRequest);
        }

        var recipeResponse = await _recipesService.AddRecipe(recipeAddRequest);
        return RedirectToAction("Index", "Recipes");
    }

    [HttpGet]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Edit(Guid recipeId)
    {
        var recipe = await _recipesService.GetRecipeByRecipeId(recipeId);
        if (recipe == null) return RedirectToAction("Index");
        var personUpdateRequest = recipe.ToRecipeUpdateRequest();
        ViewBag.Countries = (await _countriesService.GetAllCountries())
            .Select(country => new SelectListItem
            {
                Text = country.CountryName,
                Value = country.CountryId.ToString()
            });

        return View(personUpdateRequest);
    }

    [HttpPost]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Edit(RecipeUpdateRequest recipeUpdateRequest)
    {
        var recipeResponse = await _recipesService.GetRecipeByRecipeId(recipeUpdateRequest.RecipeId);
        if (recipeResponse == null) return RedirectToAction("Index");

        if (ModelState.IsValid)
        {
            var recipeUpdateResponse = await _recipesService.UpdateRecipe(recipeUpdateRequest);
            return RedirectToAction("Index", "Recipes");
        }

        ViewBag.Countries = (await _countriesService.GetAllCountries())
            .Select(country => new SelectListItem
            {
                Text = country.CountryName,
                Value = country.CountryId.ToString()
            });
        ViewBag.Errors = ModelState.Values.SelectMany(x => x.Errors)
            .Select(x => x.ErrorMessage).ToList();

        return View(recipeResponse.ToRecipeUpdateRequest());
    }

    [HttpGet]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Delete(Guid? recipeId)
    {
        var recipeResponse = await _recipesService.GetRecipeByRecipeId(recipeId);
        if (recipeResponse == null) return RedirectToAction("Index");

        return View(recipeResponse);
    }

    [HttpPost]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Delete(
        RecipeUpdateRequest recipeUpdateRequest)
    {
        var recipeResponse = await _recipesService.GetRecipeByRecipeId(recipeUpdateRequest.RecipeId);
        if (recipeResponse is null) return RedirectToAction("Index");

        await _recipesService.DeleteRecipe(recipeUpdateRequest.RecipeId);
        return RedirectToAction("Index", "Recipes");
    }

    [Route("RecipesHtml")]
    public async Task<IActionResult> RecipesHtml()
    {
        var recipes = await _recipesService.GetAllRecipes();
        return View("RecipesPDF", recipes);
    }

    [Route("RecipesPDF")]
    public async Task<IActionResult> RecipesPDF([FromServices] IBrowser browser)
    {
        var url = $"{Request.Scheme}://{Request.Host}/Recipes/RecipesHtml";

        await using var page = await browser.NewPageAsync();
        await page.EmulateMediaTypeAsync(MediaType.Screen);
        await page.GoToAsync(url, new NavigationOptions
        {
            WaitUntil = [WaitUntilNavigation.Networkidle0]
        });

        var pdfBytes = await page.PdfDataAsync(new PdfOptions
        {
            Format = PaperFormat.A4,
            Landscape = true,
            PrintBackground = true,
            MarginOptions = new MarginOptions
            {
                Top = "10mm",
                Right = "10mm",
                Bottom = "10mm",
                Left = "10mm"
            }
        });

        Response.Headers.ContentDisposition =
            $"inline; filename=\"pdf_{DateTime.Now:yyyyMMdd_HHmmss}.pdf\"";
        return File(pdfBytes, "application/pdf");
    }
}