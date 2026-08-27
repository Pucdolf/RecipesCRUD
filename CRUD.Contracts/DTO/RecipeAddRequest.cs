using CRUD.Contracts.Enums;
using CRUD.Entities;

namespace CRUD.ServicesContracts.DTO;

/// <summary>
/// Acts as a DTO for inserting a new recipe
/// </summary>
public class RecipeAddRequest
{
    public string? RecipeName { get; set; }
    public string? AuthorMail { get; set; }
    public DateTime? PublishedOn { get; set; }
    public DifficultyOptions? Difficulty { get; set; }
    public Guid? CountryId { get; set; }
    public string? Instructions { get; set; }
    public bool IsVegetarian { get; set; }

    public Recipe ToRecipe()
    {
        return new Recipe()
        {
            RecipeName = RecipeName,
            AuthorMail = AuthorMail,
            PublishedOn = PublishedOn,
            Difficulty = Difficulty.ToString(),
            CountryId = CountryId,
            Instructions = Instructions,
            IsVegetarian = IsVegetarian
        };
    }
}