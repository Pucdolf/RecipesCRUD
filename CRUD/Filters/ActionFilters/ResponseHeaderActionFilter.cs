using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUD.Api.Filters.ActionFilters;

public class ResponseHeaderActionFilter : ActionFilterAttribute, IOrderedFilter
{
    private readonly string _key;

    private readonly ILogger<ResponseHeaderActionFilter> _logger;
    private readonly string _value;

    public ResponseHeaderActionFilter(
        // ILogger<ResponseHeaderActionFilter> logger,
        string key, string value, int order)
    {
        // _logger = logger;
        _key = key;
        _value = value;
        Order = order;
    }

    // public int Order { get; }

    public override async Task OnActionExecutionAsync(
        ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // _logger.LogInformation("{FilterName}.{MethodName} before",
        //     nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));

        await next();

        // _logger.LogInformation("{FilterName}.{MethodName} after",
        //     nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));
        context.HttpContext.Response.Headers[_key] = _value;
    }
}