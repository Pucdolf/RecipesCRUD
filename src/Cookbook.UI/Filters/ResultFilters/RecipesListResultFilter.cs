using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters.ResultFilters;

public class RecipesListResultFilter : IAsyncResultFilter
{
    private readonly ILogger<RecipesListResultFilter> _logger;

    public RecipesListResultFilter(ILogger<RecipesListResultFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnResultExecutionAsync(
        ResultExecutingContext context, ResultExecutionDelegate next)
    {
        _logger.LogInformation("{FilterName}.{MethodName} - before",
            nameof(RecipesListResultFilter),
            nameof(OnResultExecutionAsync));

        // headers must be set before next() - after it the response body has already started
        context.HttpContext.Response.Headers["Last-Modified"] =
            DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        await next();

        _logger.LogInformation("{FilterName}.{MethodName} - after",
            nameof(RecipesListResultFilter),
            nameof(OnResultExecutionAsync));
    }
}