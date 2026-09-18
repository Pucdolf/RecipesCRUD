using CRUD.Api.Filters.ActionFilters;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace CRUD.Api.Controllers;

/// <summary>
///     MVC controller handling the Recipes CRUD pages and PDF export
/// </summary>
[Route("[controller]")]
public class RecipesController : Controller
{
    private readonly ICountriesService _countriesService;
    private readonly ILogger<RecipesController> _logger;
    private readonly IRecipesService _recipesService;

    /// <summary>
    ///     Creates a new RecipesController using the given services
    /// </summary>
    /// <param name="recipesService">Service used to read and write recipes</param>
    /// <param name="countriesService">Service used to read countries (for dropdowns)</param>
    /// <param name="logger">Service used to log for recipes</param>
    public RecipesController(
        IRecipesService recipesService,
        ICountriesService countriesService,
        ILogger<RecipesController> logger)
    {
        _recipesService = recipesService;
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
    [TypeFilter(typeof(RecipesListActionFilter))]
    public async Task<IActionResult> Index(
        string? searchBy,
        string? searchString,
        string? sortBy = nameof(RecipeResponse.RecipeName),
        SortOrderOptions sortOrder = SortOrderOptions.Asc)
    {
        _logger.LogInformation("Index action method of RecipesController");
        _logger.LogDebug($"searchBy:{searchBy}, searchString:{searchString}, sortBy:{sortBy}, sortOrder:{sortOrder}");

        //Moved into RecipesListActionFilter
        // ViewBag.SearchFields = new Dictionary<string, string>
        // {
        //     [nameof(RecipeResponse.RecipeName)] = "Recipe Name",
        //     [nameof(RecipeResponse.AuthorMail)] = "Author Mail",
        //     [nameof(RecipeResponse.PublishedOn)] = "Published On",
        //     [nameof(RecipeResponse.Difficulty)] = "Difficulty",
        //     [nameof(RecipeResponse.CountryName)] = "Country",
        //     [nameof(RecipeResponse.Instructions)] = "Instructions"
        // };
        
        var recipes =
            await _recipesService.GetFilteredRecipes(searchBy!, searchString);

        //Moved into RecipesListActionFilter
        // ViewBag.CurrentSearchBy = searchBy;
        // ViewBag.CurrentSearchString = searchString;

        var sortedRecipes =
            await _recipesService.GetSortedRecipes(recipes!, sortBy!, sortOrder);

        //Moved into RecipesListActionFilter
        // ViewBag.CurrentSortBy = sortBy;
        // ViewBag.CurrentSortOrder = sortOrder.ToString();

        return View(sortedRecipes);
    }

    /// <summary>
    ///     Displays the empty recipe creation form
    /// </summary>
    /// <returns>The Create view, with the countries dropdown populated</returns>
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

    /// <summary>
    ///     Handles submission of the recipe creation form
    /// </summary>
    /// <param name="recipeAddRequest">The recipe data submitted by the user</param>
    /// <returns>Redirects to Index on success, otherwise redisplays the form with validation errors</returns>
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

    /// <summary>
    ///     Displays the edit form for an existing recipe
    /// </summary>
    /// <param name="recipeId">The id of the recipe to edit</param>
    /// <returns>The Edit view pre-filled with the recipe's data, or a redirect to Index if not found</returns>
    [HttpGet]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Edit(Guid recipeId)
    {
        var recipe = await _recipesService.GetRecipeByRecipeId(recipeId);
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
    /// <param name="recipeUpdateRequest">The updated recipe data</param>
    /// <returns>Redirects to Index on success, otherwise redisplays the form with validation errors</returns>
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

    /// <summary>
    ///     Displays the delete confirmation page for a recipe
    /// </summary>
    /// <param name="recipeId">The id of the recipe to delete</param>
    /// <returns>The Delete confirmation view, or a redirect to Index if not found</returns>
    [HttpGet]
    [Route("[action]/{recipeId}")]
    public async Task<IActionResult> Delete(Guid? recipeId)
    {
        var recipeResponse = await _recipesService.GetRecipeByRecipeId(recipeId);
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
        var recipeResponse = await _recipesService.GetRecipeByRecipeId(recipeUpdateRequest.RecipeId);
        if (recipeResponse is null) return RedirectToAction("Index");

        await _recipesService.DeleteRecipe(recipeUpdateRequest.RecipeId);
        return RedirectToAction("Index", "Recipes");
    }

    /// <summary>
    ///     Renders the plain HTML recipes table used as the source page for the PDF export
    /// </summary>
    /// <returns>The RecipesPDF view containing all recipes</returns>
    [Route("RecipesHtml")]
    public async Task<IActionResult> RecipesHtml()
    {
        var recipes = await _recipesService.GetAllRecipes();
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
        var memoryStream = await _recipesService.GetRecipesCSV();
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
        var memoryStream = await _recipesService.GetRecipesExcel();
        return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"xlsx_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
}