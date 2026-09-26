using Cookbook.Core.ServiceContracts;
using Cookbook.UI.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cookbook.UI.Filters.ActionFilters;

public class RecipeCreateAndEditPostActionFilter : IAsyncActionFilter, IOrderedFilter
{
    private readonly ICountriesService _countriesService;
    private readonly ILogger<RecipeCreateAndEditPostActionFilter> _logger;

    public RecipeCreateAndEditPostActionFilter(ICountriesService countriesService,
        ILogger<RecipeCreateAndEditPostActionFilter> logger)
    {
        _countriesService = countriesService;
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.Controller is RecipesController recipesController)
        {
            if (!recipesController.ModelState.IsValid)
            {
                recipesController.ViewBag.Countries = (await _countriesService.GetAllCountries())
                    .Select(country => new SelectListItem
                    {
                        Text = country.CountryName,
                        Value = country.CountryId.ToString()
                    });
                recipesController.ViewBag.Errors = recipesController.ModelState.Values.SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                var recipeRequest = context.ActionArguments["recipeRequest"];
                context.Result = recipesController.View(recipeRequest);
            }
            else
            {
                await next();
            }
        }
        else
        {
            await next();
        }

        _logger.LogInformation("In after logic of RecipeCreateAndEditPostActionFilter Action filter");
    }

    public int Order { get; }
}