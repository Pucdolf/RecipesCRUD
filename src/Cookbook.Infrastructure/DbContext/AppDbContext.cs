using System.Text.Json;
using Cookbook.Core.Domain.Entities;
using Cookbook.Core.Domain.IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Infrastructure.DbContext;

/// <summary>
///     EF Core database context for the application, exposing the Countries and Recipes tables
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    /// <summary>
    ///     Creates a new AppDbContext with the given options (connection string, provider, etc.)
    /// </summary>
    /// <param name="options">Options used to configure this context</param>
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public virtual DbSet<Country> Countries { get; set; }
    public virtual DbSet<Recipe> Recipes { get; set; }

    /// <summary>
    ///     Configures the entity model: table mappings, seed data, Fluent API constraints and relations
    /// </summary>
    /// <param name="modelBuilder">Builder used to construct the model for this context</param>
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

        //Fluent API
        modelBuilder.Entity<Recipe>().Property(prop => prop.RecipeCode)
            .HasColumnName("RecipeCode")
            .HasColumnType("varchar(8)")
            .HasDefaultValue("ABC12345");

        // modelBuilder.Entity<Recipe>().HasIndex(prop => prop.RecipeCode).IsUnique();

        modelBuilder.Entity<Recipe>().HasCheckConstraint("CHK_RecipeCode", "len([RecipeCode]) = 8");

        //table relations
        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasOne<Country>(r => r.Country)
                .WithMany(c => c.Recipes)
                .HasForeignKey(r => r.CountryId);
        });
    }

    /// <summary>
    ///     Calls the [dbo].[GetAllRecipes] stored procedure to fetch all recipes
    /// </summary>
    /// <returns>List of Recipe entities returned by the stored procedure</returns>
    public List<Recipe> sp_GetAllRecipes()
    {
        return
        [
            .. Recipes
                .FromSqlRaw("EXECUTE [dbo].[GetAllRecipes]")
        ];
    }

    /// <summary>
    ///     Calls the [dbo].[InsertRecipe] stored procedure to insert a new recipe
    /// </summary>
    /// <param name="recipe">The recipe to insert</param>
    /// <returns>Number of rows affected by the stored procedure</returns>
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