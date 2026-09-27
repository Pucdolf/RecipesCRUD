using Cookbook.Core.Domain.IdentityEntities;
using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Core.ServiceContracts;
using Cookbook.Core.Services;
using Cookbook.Infrastructure.DbContext;
using Cookbook.Infrastructure.Repositories;
using Cookbook.UI.Filters.ActionFilters;
using Cookbook.UI.Filters.ResultFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuppeteerSharp;

namespace Cookbook.UI.StartupExtensions;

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
            options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
        });
        services.AddScoped<ICountriesRepository, CountriesRepository>();
        services.AddScoped<IRecipesRepository, RecipesRepository>();
        // services.AddScoped<IRecipesGetterService, RecipesGetterService>();
        // services.AddScoped<IRecipesGetterService, RecipesGetterServiceChild>();
        services.AddScoped<RecipesGetterService>();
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

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser().Build();

            options.AddPolicy("NotAuthenticated",
                policy =>
                {
                    policy.RequireAssertion(context =>
                    {
                        return context.User.Identity is not { IsAuthenticated: true };
                    });
                });
        });

        services.ConfigureApplicationCookie(options => { options.LoginPath = "/Account/Login"; });

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequiredUniqueChars = 3;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddUserStore<UserStore<ApplicationUser, ApplicationRole, AppDbContext, Guid>>()
            .AddRoleStore<RoleStore<ApplicationRole, AppDbContext, Guid>>();

        services.AddHttpLogging(options =>
        {
            options.LoggingFields = HttpLoggingFields.RequestProperties |
                                    HttpLoggingFields.ResponsePropertiesAndHeaders;
        });

        return services;
    }
}