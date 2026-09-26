using System.Linq.Expressions;
using Cookbook.Core.Domain.Entities;
using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cookbook.Infrastructure.Repositories;

//TODO Create Unit of Work for SaveChangesAsync
public class RecipesRepository : IRecipesRepository
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<RecipesRepository> _logger;

    public RecipesRepository(
        AppDbContext dbContext,
        ILogger<RecipesRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Recipe> AddRecipe(Recipe recipe)
    {
        // _appDbContext.sp_InsertRecipe(recipe);
        await _dbContext.Recipes.AddAsync(recipe);
        await _dbContext.SaveChangesAsync();
        return recipe;
    }

    public async Task<List<Recipe>> GetAllRecipes()
    {
        //stored procedure
        // return _appDbContext.sp_GetAllRecipes()
        //     .Select(r => r.ToRecipeResponse).ToList();
        return await _dbContext.Recipes.Include("Country").ToListAsync();
    }

    public async Task<Recipe?> GetRecipeById(Guid id)
    {
        return await _dbContext.Recipes.Include("Country")
            .FirstOrDefaultAsync(recipe => recipe.RecipeId == id);
    }

    public Task<Recipe?> GetRecipeByName(string name)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Recipe>> GetFilteredRecipes(Expression<Func<Recipe, bool>> predicate)
    {
        _logger.LogInformation("{RepositoryName}.{MethodName} method",
            nameof(RecipesRepository),
            nameof(GetFilteredRecipes));
        return await _dbContext.Recipes.Include("Country")
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<bool> DeleteRecipeById(Guid id)
    {
        _dbContext.Recipes.RemoveRange(_dbContext.Recipes.Where(recipe => recipe.RecipeId == id));
        var rowsDeleted = await _dbContext.SaveChangesAsync();
        return rowsDeleted > 0;
    }

    public async Task<Recipe> UpdateRecipe(Recipe recipe)
    {
        var matchingRecipe = await _dbContext.Recipes
            .FirstOrDefaultAsync(r => r.RecipeId == recipe.RecipeId);

        if (matchingRecipe == null) return recipe;

        matchingRecipe.RecipeId = recipe.RecipeId;
        matchingRecipe.RecipeName = recipe.RecipeName;
        matchingRecipe.AuthorMail = recipe.AuthorMail;
        matchingRecipe.PublishedOn = recipe.PublishedOn;
        matchingRecipe.CountryId = recipe.CountryId;
        matchingRecipe.IsVegetarian = recipe.IsVegetarian;
        matchingRecipe.Difficulty = recipe.Difficulty;
        matchingRecipe.Instructions = recipe.Instructions;
        matchingRecipe.RecipeCode = recipe.RecipeCode;

        _dbContext.Recipes.Update(matchingRecipe);
        await _dbContext.SaveChangesAsync();

        return matchingRecipe;
    }
}