using CRUD.ServicesContracts.DTO;

namespace CRUD.Contracts;

public interface IRecipesService
{
    RecipeResponse? AddRecipe(RecipeAddRequest recipeAddRequest);
}