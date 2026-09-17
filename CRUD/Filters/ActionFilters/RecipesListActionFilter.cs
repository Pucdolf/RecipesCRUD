using CRUD.Services;
using CRUD.ServicesContracts.DTO;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUD.Api.Filters.ActionFilters;

public class RecipesListActionFilter : IActionFilter
{
    private readonly ILogger<RecipesService> _logger;

    public RecipesListActionFilter(ILogger<RecipesService> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogInformation("RecipesListActionFilter.OnActionExecuting method");

        if (context.ActionArguments.ContainsKey("searchBy"))
        {
            string? searchBy = context.ActionArguments["searchBy"].ToString();
            if (!string.IsNullOrEmpty(searchBy))
            {
                var searchByOptions = new List<string>()
                {
                    nameof(RecipeResponse.RecipeName),
                    nameof(RecipeResponse.AuthorMail),
                    nameof(RecipeResponse.PublishedOn),
                    nameof(RecipeResponse.CountryId),
                    nameof(RecipeResponse.Difficulty),
                    nameof(RecipeResponse.Instructions),
                    nameof(RecipeResponse.IsVegetarian),
                };

                if (searchByOptions.All(t => t != searchBy))
                {
                    _logger.LogInformation("searchBy actual value {searchBy}", searchBy);
                    context.ActionArguments["searchBy"] = nameof(RecipeResponse.RecipeName);
                    _logger.LogInformation("searchBy  value {searchBy}", context.ActionArguments["searchBy"]);
                }
            }
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _logger.LogInformation("RecipesListActionFilter.OnActionExecuted method");
        // throw new NotImplementedException();
    }
}