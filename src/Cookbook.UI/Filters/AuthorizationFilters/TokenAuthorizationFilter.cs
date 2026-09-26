using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters.AuthorizationFilters;

public class TokenAuthorizationFilter : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (!context.HttpContext.Request.Cookies.ContainsKey("Authorization"))
        {
            context.Result = new StatusCodeResult(StatusCodes.Status401Unauthorized);
            return;
        }

        if (context.HttpContext.Request.Cookies["Authorization"] != "A100")
            context.Result = new StatusCodeResult(StatusCodes.Status401Unauthorized);
    }
}