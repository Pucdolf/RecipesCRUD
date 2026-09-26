using Serilog;

namespace Cookbook.UI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly IDiagnosticContext _diagnosticContext;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IDiagnosticContext diagnosticContext)
    {
        _next = next;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            if (e.InnerException == null)
                _logger.LogError("{ExceptionType} {ExceptionMessage}", e.GetType().ToString(), e.Message);
            else
                _logger.LogError("{ExceptionType} {ExceptionMessage}", e.InnerException.GetType().ToString(),
                    e.Message);

            // context.Response.StatusCode = 500;
            // await context.Response.WriteAsync("Error occured");

            throw;
        }
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}