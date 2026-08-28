using CRUD.Contracts;
using CRUD.ServicesContracts.DTO;

namespace CRUD.ServicesContracts;

public class RecipeService : IRecipesService
{
    private readonly List<RecipeResponse> _recipes;

    public RecipeResponse? AddRecipe(RecipeAddRequest? recipeAddRequest)
    {
        throw new NotImplementedException();
    }

    public List<RecipeResponse>? GetAllRecipes()
    {
        throw new NotImplementedException();
    }
}