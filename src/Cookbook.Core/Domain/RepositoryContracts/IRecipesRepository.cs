using System.Linq.Expressions;
using Cookbook.Core.Domain.Entities;

namespace Cookbook.Core.Domain.RepositoryContracts;

/// <summary>
/// </summary>
public interface IRecipesRepository
{
    /// <summary>
    /// </summary>
    /// <param name="recipe"></param>
    /// <returns></returns>
    Task<Recipe> AddRecipe(Recipe recipe);

    /// <summary>
    /// </summary>
    /// <returns></returns>
    Task<List<Recipe>> GetAllRecipes();

    /// <summary>
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<Recipe?> GetRecipeById(Guid id);

    /// <summary>
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    Task<Recipe?> GetRecipeByName(string name);

    /// <summary>
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<List<Recipe>> GetFilteredRecipes(Expression<Func<Recipe, bool>> predicate);

    /// <summary>
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<bool> DeleteRecipeById(Guid id);

    /// <summary>
    /// </summary>
    /// <param name="recipe"></param>
    /// <returns></returns>
    Task<Recipe> UpdateRecipe(Recipe recipe);
}