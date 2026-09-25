using CRUD.ServicesContracts.DTO;

namespace CRUD.ServicesContracts;

/// <summary>
///     Represents business logic for manipulating Recipe object
/// </summary>
public interface IRecipesUpdaterService
{
    /// <summary>
    ///     Updated Recipe data based on given id
    /// </summary>
    /// <param name="recipeUpdateRequest"></param>
    /// <returns>Returns updated recipe as RecipeResponse type</returns>
    Task<RecipeResponse?> UpdateRecipe(RecipeUpdateRequest? recipeUpdateRequest);
}