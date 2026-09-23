using CRUD.Api.Filters.ActionFilters;
using CRUD.Api.Filters.ResultFilters;
using CRUD.Entities;
using CRUD.Repositories;
using CRUD.RepositoriesContracts;
using CRUD.Services;
using CRUD.ServicesContracts;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.EntityFrameworkCore;
using PuppeteerSharp;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
// builder.Logging.ClearProviders().AddConsole().AddDebug().AddEventLog();
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services);
});
builder.Services.AddControllersWithViews(options =>
{
    // options.Filters.Add<ResponseHeaderActionFilter>(5 );
    var logger = builder.Services.BuildServiceProvider()
        .GetRequiredService<ILogger<ResponseHeaderActionFilter>>();
    options.Filters.Add(new ResponseHeaderActionFilter(logger, "Custom-GlobalKey", "Custom-GlobalValue", 2));
});
builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
builder.Services.AddScoped<IRecipesRepository, RecipesRepository>();
builder.Services.AddScoped<IRecipesService, RecipesService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<RecipesListResultFilter>();

if (!builder.Environment.IsEnvironment("Test"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
    });
    var browserFetcher = new BrowserFetcher();
    await browserFetcher.DownloadAsync();
    var browser = await Puppeteer.LaunchAsync(new LaunchOptions
    {
        Headless = true
    });
    builder.Services.AddSingleton<IBrowser>(browser);
}

builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestProperties |
                            HttpLoggingFields.ResponsePropertiesAndHeaders;
});

var app = builder.Build();

if (builder.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

app.UseHttpLogging();
app.UseSerilogRequestLogging();

// app.Logger.LogDebug("Debug-message");
// app.Logger.LogInformation("Information-message");
// app.Logger.LogWarning("Warning-message");
// app.Logger.LogError("Error-message");
// app.Logger.LogCritical("Crtical-message");

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();


await app.RunAsync();

//to make Program class accessible in Testst (top-level statements)
public partial class Program
{
}