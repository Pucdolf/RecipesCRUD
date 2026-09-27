using Cookbook.UI.Middleware;
using Cookbook.UI.StartupExtensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// builder.Logging.ClearProviders().AddConsole().AddDebug().AddEventLog();
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services);
});

await builder.Services.ConfigureServices(builder.Configuration, builder.Environment);

var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error", "?statusCode={0}");
    app.UseExceptionHandlingMiddleware();
}

app.UseHttpLogging();
app.UseSerilogRequestLogging();
app.UseHsts();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

//Convetional routing
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        "areas", "{area:exists}/{controller=Home}/{action=Index}");
    endpoints.MapControllerRoute(
        "default", "{controller}/{action}");
});
await app.RunAsync();

//to make Program class accessible in Testst (top-level statements)
public abstract partial class Program
{
}