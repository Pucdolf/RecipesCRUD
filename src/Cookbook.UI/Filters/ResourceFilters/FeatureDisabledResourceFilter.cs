using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters.ResourceFilters;

public class FeatureDisabledResourceFilter : IAsyncResourceFilter
{
    private readonly bool _isDisabled;
    private readonly ILogger<FeatureDisabledResourceFilter> _logger;

    public FeatureDisabledResourceFilter(
        ILogger<FeatureDisabledResourceFilter> logger, bool isDisabled = true)
    {
        _logger = logger;
        _isDisabled = isDisabled;
    }

    public async Task OnResourceExecutionAsync(
        ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        _logger.LogInformation("{FilterName}.{MethodName} - before",
            nameof(FeatureDisabledResourceFilter), nameof(OnResourceExecutionAsync));

        if (_isDisabled)
            context.Result =
                new StatusCodeResult(StatusCodes.Status501NotImplemented);
        else
            await next();

        _logger.LogInformation("{FilterName}.{MethodName} - after",
            nameof(FeatureDisabledResourceFilter), nameof(OnResourceExecutionAsync));
    }
}