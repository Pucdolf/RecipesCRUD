using Cookbook.Core.DTO;
using Cookbook.Core.Enums;
using Cookbook.Core.ServiceContracts;
using Cookbook.UI.Filters;
using Cookbook.UI.Filters.ActionFilters;
using Cookbook.UI.Filters.AuthorizationFilters;
using Cookbook.UI.Filters.ResourceFilters;
using Cookbook.UI.Filters.ResultFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace Cookbook.UI.Controllers;

/// <summary>
///     MVC controller handling the Recipes CRUD pages and PDF export
/// </summary>
[Route("[controller]")]
// [TypeFilter(typeof(ResponseHeaderActionFilter),
//     Arguments = ["X-Custom-ControllerKey", "Custom-ControllerValue", 3],
//     Order = 3)]
[ResponseHeaderFilterFactory("X-Custom-ControllerKey", "Custom-ControllerValue", 3)]
// [TypeFilter(typeof(HandleExceptionFilter))]
[TypeFilter(typeof(RecipeAlwaysRunResultFilter))]
[Authorize]
public class RecipesController : Controller
{
    private readonly ICountriesService _countriesService;
    private readonly ILogger<RecipesController> _logger;
    private readonly IRecipesAdderService _recipesAdderService;
    private readonly IRecipesDeleterService _recipesDeleterService;
    private readonly IRecipesGetterService _recipesGetterService;
    private readonly IRecipesSorterService _recipesSorterService;
    private readonly IRecipesUpdaterService _recipesUpdaterService;

    /// <summary>
    ///     Creates a new RecipesController using the given services
    /// </summary>
    /// <param name="recipesGetterService">Service used to read and export recipes</param>
    /// <param name="recipesAdderService">Service used to add recipes</param>
    /// <param name="recipesUpdaterService">Service used to update recipes</param>
    /// <param name="recipesDeleterService">Service used to delete recipes</param>
    /// <param name="recipesSorterService">Service used to sort recipes</param>
    /// <param name="countriesService">Service used to read countries (for dropdowns)</param>
    /// <param name="logger">Service used to log for recipes</param>
    public RecipesController(
        IRecipesGetterService recipesGetterService,
        IRecipesAdderService recipesAdderService,
        IRecipesUpdaterService recipesUpdaterService,
        IRecipesDeleterService recipesDeleterService,
        IRecipesSorterService recipesSorterService,
        ICountriesService countriesService,
        ILogger<RecipesController> logger)
    {
        _recipesGetterService = recipesGetterService;
        _recipesAdderService = recipesAdderService;
        _recipesUpdaterService = recipesUpdaterService;
        _recipesDeleterService = recipesDeleterService;
        _recipesSorterService = recipesSorterService;
        _countriesService = countriesService;
        _logger = logger;
    }

    /// <summary>
    ///     Displays the list of recipes, with optional search and sort applied
    /// </summary>
    /// <param name="searchBy">Recipe field to search by</param>
    /// <param name="searchString">Text to search for</param>
    /// <param name="sortBy">Recipe field to sort by</param>
    /// <param name="sortOrder">Ascending or descending sort order</param>
    /// <returns>The Recipes index view with the filtered and sorted recipe list</returns>
    [HttpGet]
    [Route("[action]")]
    [Route("/")]
    [TypeFilter(typeof(RecipesListActionFilter), Order = 4)]
    // [TypeFilter(typeof(ResponseHeaderActionFilter),
    //     Arguments = ["X-Custom-ActionKey", "Custom-ActionValue", 1],
    //     Order = 1)]
    [ResponseHeaderFilterFactory("X-Custom-ActionKey", "Custom-ActionValue", 1)]
    [ServiceFilter(typeof(RecipesListResultFilter))]
    [SkipFilter]
    public async Task<IActionResult> Index(
        string? searchBy,
        string? searchString,
        string? sortBy = nameof(RecipeResponse.RecipeName),
        SortOrderOptions sortOrder = SortOrderOptions.Asc)
    {
        _logger.LogInformation("{ControllerName}.{MethodName} method",
            nameof(RecipesController),
            nameof(Index));
        _logger.LogDebug(
            "{SearchBy} {SearchString} {SortBy} {SortOrder}",
            searchBy, searchString, sortBy, sortOrder);

        var recipes =
            await _recipesGetterService.GetFilteredRecipes(searchBy!, searchString);

        var sortedRecipes =
            await _recipesSorterService.GetSortedRecipes(recipes!, sortBy!, sortOrder);

        return View(sortedRecipes);
    }

    /// <summary>
    ///     Displays the empty recipe creation form
    /// </summary>
    /// <returns>The Create view, with the countries dropdown populated</returns>
    [HttpGet]
    [Route("[action]")]
    // [TypeFilter(typeof(ResponseHeaderActionFilter),
    //     Arguments = ["My-ActionKey", "My-ActionValue", 5])]
    [ResponseHeaderFilterFactory("My-ActionKey", "My-ActionValue", 5)]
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

    /// <summary>
    ///     Handles submission of the recipe creation form
    /// </summary>
    /// <param name="recipeRequest">The recipe data submitted by the user</param>
    /// <returns>Redirects to Index on success, otherwise redisplays the form with validation errors</returns>
    [HttpPost]
    [Route("[action]")]
    [TypeFilter(typeof(RecipeCreateAndEditPostActionFilter))]
    [TypeFilter(typeof(FeatureDisabledResourceFilter), Arguments = [false])]
    public async Task<IActionResult> Create(RecipeAddRequest recipeRequest)
    {
        var recipeResponse = await _recipesAdderService.AddRecipe(recipeRequest);
        return RedirectToAction("Index", "Recipes");
    }

    /// <summary>
    ///     Displays the edit form for an existing recipe
    /// </summary>
    /// <param name="recipeId">The id of the recipe to edit</param>
    /// <returns>The Edit view pre-filled with the recipe's data, or a redirect to Index if not found</returns>
    [HttpGet]
    [Route("[action]/{recipeId}")]
    [TypeFilter(typeof(TokenResultFilter))]
    public async Task<IActionResult> Edit(Guid recipeId)
    {
        var recipe = await _recipesGetterService.GetRecipeByRecipeId(recipeId);
        if (recipe == null) return RedirectToAction("Index");
        var recipeUpdateRequest = recipe.ToRecipeUpdateRequest();
        ViewBag.Countries = (await _countriesService.GetAllCountries())
            .Select(country => new SelectListItem
            {
                Text = country.CountryName,
                Value = country.CountryId.ToString()
            });

        return View(recipeUpdateRequest);
    }

    /// <summary>
    ///     Handles submission of the recipe edit form
    /// </summary>
    /// <param name="recipeRequest">The updated recipe data</param>
    /// <returns>Redirects to Index on success, otherwise redisplays the form with validation errors</returns>
    [HttpPost]
    [Route("[action]/{recipeId}")]
    [TypeFilter(typeof(RecipeCreateAndEditPostActionFilter))]
    [TypeFilter(typeof(TokenAuthorizationFilter))]
    public async Task<IActionResult> Edit(RecipeUpdateRequest recipeRequest)
    {
        var recipeResponse = await _recipesGetterService.GetRecipeByRecipeId(recipeRequest.RecipeId);
        if (recipeResponse == null) return RedirectToAction("Index");

        var recipeUpdateResponse = await _recipesUpdaterService.UpdateRecipe(recipeRequest);
        return RedirectToAction("Index", "Recipes");
    }

    /// <summary>
    ///     Displays the delete confirmation page for a recipe
    /// </summary>
    /// <param name="recipeId">The id of the recipe to delete</param>
    /// <returns>The Delete confirmation view, or a redirect to Index if not found</returns>
    [HttpGet]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Delete(Guid? recipeId)
    {
        var recipeResponse = await _recipesGetterService.GetRecipeByRecipeId(recipeId);
        if (recipeResponse == null) return RedirectToAction("Index");

        return View(recipeResponse);
    }

    /// <summary>
    ///     Handles confirmation of recipe deletion
    /// </summary>
    /// <param name="recipeUpdateRequest">Carries the id (RecipeId) of the recipe to delete</param>
    /// <returns>Redirects to Index after deleting the recipe</returns>
    [HttpPost]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Delete(
        RecipeUpdateRequest recipeUpdateRequest)
    {
        var recipeResponse = await _recipesGetterService.GetRecipeByRecipeId(recipeUpdateRequest.RecipeId);
        if (recipeResponse is null) return RedirectToAction("Index");

        await _recipesDeleterService.DeleteRecipe(recipeUpdateRequest.RecipeId);
        return RedirectToAction("Index", "Recipes");
    }

    /// <summary>
    ///     Renders the plain HTML recipes table used as the source page for the PDF export
    /// </summary>
    /// <returns>The RecipesPDF view containing all recipes</returns>
    [Route("RecipesHtml")]
    public async Task<IActionResult> RecipesHtml()
    {
        var recipes = await _recipesGetterService.GetAllRecipes();
        return View("RecipesPDF", recipes);
    }

    /// <summary>
    ///     Generates a PDF export of the recipes table using a headless Chromium browser
    /// </summary>
    /// <param name="browser">Shared headless browser instance injected from DI</param>
    /// <returns>The generated PDF file, displayed inline in the browser</returns>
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

    /// <summary>
    ///     Generates a CSV export of all recipes
    /// </summary>
    /// <returns>The generated CSV file as a download</returns>
    [Route("RecipesCSV")]
    public async Task<IActionResult> RecipesCSV()
    {
        var memoryStream = await _recipesGetterService.GetRecipesCSV();
        return File(memoryStream, "application/octet-stream",
            $"csv_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }


    /// <summary>
    ///     Generates an Excel (.xlsx) export of all recipes
    /// </summary>
    /// <returns>The generated Excel file as a download</returns>
    [Route("RecipesExcel")]
    public async Task<IActionResult> RecipesExcel()
    {
        var memoryStream = await _recipesGetterService.GetRecipesExcel();
        return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"xlsx_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
}