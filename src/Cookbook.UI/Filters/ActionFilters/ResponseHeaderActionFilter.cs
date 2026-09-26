using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters.ActionFilters;

public class ResponseHeaderFilterFactoryAttribute :
    Attribute, IFilterFactory, IOrderedFilter
{
    public ResponseHeaderFilterFactoryAttribute(string key, string value, int order)
    {
        Key = key;
        Value = value;
        Order = order;
    }

    private string Key { get; }
    private string Value { get; }

    public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
    {
        var filter = serviceProvider.GetRequiredService<ResponseHeaderActionFilter>();
        filter.Key = Key;
        filter.Value = Value;
        filter.Order = Order;
        return filter;
    }

    public bool IsReusable => false;
    public int Order { get; }
}

public class ResponseHeaderActionFilter : IAsyncActionFilter, IOrderedFilter
{
    private readonly ILogger<ResponseHeaderActionFilter> _logger;

    public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger)
    {
        _logger = logger;
    }

    public string? Key { get; set; }
    public string? Value { get; set; }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context, ActionExecutionDelegate next)
    {
        _logger.LogInformation("{FilterName}.{MethodName} before",
            nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));

        await next();

        _logger.LogInformation("{FilterName}.{MethodName} after",
            nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));
        if (Key != null) context.HttpContext.Response.Headers[Key] = Value;
    }

    public int Order { get; set; }
}