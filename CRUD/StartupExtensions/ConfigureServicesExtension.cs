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

namespace CRUD.Api.StartupExtensions;

public static class ConfigureServicesExtension
{
    public static async Task<IServiceCollection> ConfigureServices(
        this IServiceCollection services,
        IConfiguration configuration, IWebHostEnvironment environment)
    {
        services.AddTransient<ResponseHeaderActionFilter>();
        services.AddControllersWithViews(options =>
        {
            // options.Filters.Add<ResponseHeaderActionFilter>(5 );
            // var logger = services.BuildServiceProvider()
            //     .GetRequiredService<ILogger<ResponseHeaderActionFilter>>();
            options.Filters.Add(new ResponseHeaderFilterFactoryAttribute("Custom-GlobalKey", "Custom-GlobalValue", 2));
        });
        services.AddScoped<ICountriesRepository, CountriesRepository>();
        services.AddScoped<IRecipesRepository, RecipesRepository>();
        // services.AddScoped<IRecipesGetterService, RecipesGetterService>();
        // services.AddScoped<IRecipesGetterService, RecipesGetterServiceChild>();
        services.AddScoped<IRecipesGetterService, RecipesGetterServiceWithFewExcelFields>();
        services.AddScoped<IRecipesAdderService, RecipesAdderService>();
        services.AddScoped<IRecipesUpdaterService, RecipesUpdaterService>();
        services.AddScoped<IRecipesDeleterService, RecipesDeleterService>();
        services.AddScoped<IRecipesSorterService, RecipesSorterService>();
        services.AddScoped<ICountriesService, CountriesService>();
        services.AddScoped<RecipesListResultFilter>();

        if (!environment.IsEnvironment("Test"))
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            var browserFetcher = new BrowserFetcher();
            await browserFetcher.DownloadAsync();
            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = true
            });
            services.AddSingleton<IBrowser>(browser);
        }

        services.AddHttpLogging(options =>
        {
            options.LoggingFields = HttpLoggingFields.RequestProperties |
                                    HttpLoggingFields.ResponsePropertiesAndHeaders;
        });

        return services;
    }
}