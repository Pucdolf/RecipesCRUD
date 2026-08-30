using CRUD.Contracts;
using CRUD.Services;
using CRUD.ServicesContracts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IRecipesService, RecipeService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();

var app = builder.Build();

if (builder.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

await app.RunAsync();