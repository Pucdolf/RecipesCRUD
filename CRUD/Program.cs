using CRUD.Entities;
using CRUD.Repositories;
using CRUD.RepositoriesContracts;
using CRUD.Services;
using CRUD.ServicesContracts;
using Microsoft.EntityFrameworkCore;
using PuppeteerSharp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
builder.Services.AddScoped<IRecipesRepository, RecipesRepository>();
builder.Services.AddScoped<IRecipesService, RecipesService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();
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

var app = builder.Build();

if (builder.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();


await app.RunAsync();

//to make Program class accessible in Testst (top-level statements)
public partial class Program
{
}