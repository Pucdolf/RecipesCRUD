using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters.ExceptionFilters;

public class HandleExceptionFilter : IAsyncExceptionFilter
{
    private readonly IHostEnvironment _hostEnvironment;
    private readonly ILogger<HandleExceptionFilter> _logger;

    public HandleExceptionFilter(
        ILogger<HandleExceptionFilter> logger, IHostEnvironment hostEnvironment)
    {
        _logger = logger;
        _hostEnvironment = hostEnvironment;
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        _logger.LogError("Exception filter {FilterName}.{MethodName}" +
                         "\n{ExceptionType}\n{ExceptionMessage}",
            nameof(HandleExceptionFilter), nameof(OnExceptionAsync),
            context.Exception.GetType().ToString(), context.Exception.Message);

        if (_hostEnvironment.IsDevelopment())
            context.Result = new ContentResult
            {
                Content = context.Exception.Message,
                StatusCode = StatusCodes.Status500InternalServerError
            };
    }
}