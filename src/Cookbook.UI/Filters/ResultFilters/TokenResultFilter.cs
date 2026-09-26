using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters.ResultFilters;

public class TokenResultFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        context.HttpContext.Response.Cookies.Append("Authorization", "A100");
        await next();
    }
}