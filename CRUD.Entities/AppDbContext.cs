using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Entities;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Country> Countries { get; set; }
    public DbSet<Recipe> Recipes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Country>().ToTable("Countries");
        modelBuilder.Entity<Recipe>().ToTable("Recipes");

        modelBuilder.Entity<Country>().HasData(
            new Country
            {
                CountryId = Guid.Parse("eb3005fc-fca9-4ffa-8a7b-95c315331930"),
                CountryName = "Poland"
            });

        var countriesJson = File.ReadAllText("countries.json");
        var countries = JsonSerializer.Deserialize<List<Country>>(countriesJson);
        if (countries != null)
            foreach (var country in countries)
                modelBuilder.Entity<Country>().HasData(country);

        var recipesJson = File.ReadAllText("recipes.json");
        var recipes = JsonSerializer.Deserialize<List<Recipe>>(recipesJson);
        if (recipes != null)
            foreach (var recipe in recipes)
                modelBuilder.Entity<Recipe>().HasData(recipe);
    }

    public List<Recipe> sp_GetAllRecipes()
    {
        return
        [
            .. Recipes
                .FromSqlRaw("EXECUTE [dbo].[GetAllRecipes]")
        ];
    }

    public int sp_InsertRecipe(Recipe recipe)
    {
        var parameters = new[]
        {
            new SqlParameter(@"AuthorMail", recipe.AuthorMail),
            new SqlParameter(@"CountryId", recipe.CountryId),
            new SqlParameter(@"Difficulty", recipe.Difficulty),
            new SqlParameter(@"Instructions", recipe.Instructions),
            new SqlParameter(@"IsVegetarian", recipe.IsVegetarian),
            new SqlParameter(@"PublishedOn", recipe.PublishedOn),
            new SqlParameter(@"RecipeId", recipe.RecipeId),
            new SqlParameter(@"RecipeName", recipe.RecipeName)
        };

        return Database.ExecuteSqlRaw(
            "EXECUTE [dbo].[InsertRecipe] @AuthorMail, @CountryId, @Difficulty," +
            " @Instructions, @IsVegetarian ,@PublishedOn, @RecipeId, @RecipeName", parameters);
    }
}