using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters.ResultFilters;

public class RecipeAlwaysRunResultFilter : IAsyncAlwaysRunResultFilter
{
    public async Task OnResultExecutionAsync(
        ResultExecutingContext context, ResultExecutionDelegate next)
    {
        //demo - before
        if (context.Filters.OfType<SkipFilter>().Any())
        {
            await next();
            return;
        }

        await next();
        //demo - afterT
    }
}