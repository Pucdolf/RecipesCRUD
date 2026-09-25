using CRUD.Api.Controllers;
using CRUD.Services;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUD.Api.Filters.ActionFilters;

public class RecipesListActionFilter : IActionFilter
{
    private readonly ILogger<RecipesDeleterService> _logger;

    public RecipesListActionFilter(ILogger<RecipesDeleterService> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogInformation("{FilterName}.{MethodName} method",
            nameof(RecipesListActionFilter),
            nameof(OnActionExecuting));

        context.HttpContext.Items["arguments"] = context.ActionArguments;

        if (!context.ActionArguments.ContainsKey("searchBy")) return;
        var searchBy = context.ActionArguments["searchBy"].ToString();

        if (string.IsNullOrEmpty(searchBy)) return;
        var searchByOptions = new List<string>
        {
            nameof(RecipeResponse.RecipeName),
            nameof(RecipeResponse.AuthorMail),
            nameof(RecipeResponse.PublishedOn),
            nameof(RecipeResponse.CountryId),
            nameof(RecipeResponse.Difficulty),
            nameof(RecipeResponse.Instructions),
            nameof(RecipeResponse.IsVegetarian)
        };

        if (searchByOptions.Any(t => t == searchBy)) return;
        _logger.LogInformation("Invalid {SearchBy} value, normalizing to {NormalizedSearchBy}",
            searchBy,
            nameof(RecipeResponse.RecipeName));
        context.ActionArguments["searchBy"] = nameof(RecipeResponse.RecipeName);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _logger.LogInformation("{FilterName}.{MethodName} method",
            nameof(RecipesListActionFilter),
            nameof(OnActionExecuted));

        var recipesController = (RecipesController)context.Controller;
        var parameters = (IDictionary<string, object?>?)context.HttpContext.Items["arguments"];

        if (parameters == null) return;
        if (parameters.TryGetValue("searchBy", out var searchBy))
            recipesController.ViewData["CurrentSearchBy"] = searchBy;

        if (parameters.TryGetValue("searchString", out var searchString))
            recipesController.ViewData["CurrentSearchString"] = searchString;

        if (parameters.TryGetValue("sortBy", out var sortBy))
            recipesController.ViewData["CurrentSortBy"] = sortBy;
        else
            recipesController.ViewData["CurrentSortBy"] = nameof(RecipeResponse.RecipeName);

        if (parameters.TryGetValue("sortOrder", out var sortOrder))
            recipesController.ViewData["CurrentSortOrder"] = sortOrder?.ToString();
        else
            recipesController.ViewData["CurrentSortOrder"] = nameof(SortOrderOptions.Asc);

        recipesController.ViewBag.SearchFields = new Dictionary<string, string>
        {
            [nameof(RecipeResponse.RecipeName)] = "Recipe Name",
            [nameof(RecipeResponse.AuthorMail)] = "Author Mail",
            [nameof(RecipeResponse.PublishedOn)] = "Published On",
            [nameof(RecipeResponse.Difficulty)] = "Difficulty",
            [nameof(RecipeResponse.CountryName)] = "Country",
            [nameof(RecipeResponse.Instructions)] = "Instructions"
        };
    }
}