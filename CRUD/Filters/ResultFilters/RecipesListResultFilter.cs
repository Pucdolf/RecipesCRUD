using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUD.Api.Filters.ResultFilters;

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

        await next();

        _logger.LogInformation("{FilterName}.{MethodName} - after",
            nameof(RecipesListResultFilter),
            nameof(OnResultExecutionAsync));

        context.HttpContext.Response.Headers["Last-Modified"] =
            DateTime.Now.ToString("yyyy-MM-dd HH:mm");
    }
}