using System.ComponentModel.DataAnnotations;
using CRUD.Entities;
using CRUD.ServicesContracts.Enums;

namespace CRUD.ServicesContracts.DTO;

/// <summary>
///     Acts as a DTO for inserting a new recipe
/// </summary>
public class RecipeAddRequest
{
    [Required(ErrorMessage = "Recipe name is required")]
    public string? RecipeName { get; set; }

    [Required(ErrorMessage = "Author mail is required")]
    [EmailAddress(ErrorMessage = "Email should be a valid email address ")]
    [DataType(DataType.EmailAddress)]
    public string? AuthorMail { get; set; }

    [DataType(DataType.DateTime)] public DateTime? PublishedOn { get; set; }

    public DifficultyOptions? Difficulty { get; set; }
    public Guid? CountryId { get; set; }
    public string? Instructions { get; set; }
    public bool IsVegetarian { get; set; }

    public Recipe ToRecipe()
    {
        return new Recipe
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