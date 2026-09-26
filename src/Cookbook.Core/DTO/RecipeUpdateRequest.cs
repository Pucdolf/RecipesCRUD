using System.ComponentModel.DataAnnotations;
using Cookbook.Core.Domain.Entities;
using Cookbook.Core.Enums;

namespace Cookbook.Core.DTO;

/// <summary>
///     Represents the DTO class that contains the recipe details to update
/// </summary>
public class RecipeUpdateRequest
{
    [Required(ErrorMessage = "Recipe Id is required")]
    public Guid RecipeId { get; set; }

    [Required(ErrorMessage = "Recipe name is required")]
    public string? RecipeName { get; set; }

    [Required(ErrorMessage = "Author mail is required")]
    [EmailAddress(ErrorMessage = "Email should be a valid email address ")]
    public string? AuthorMail { get; set; }

    public DateTime? PublishedOn { get; set; }
    public DifficultyOptions? Difficulty { get; set; }
    public Guid? CountryId { get; set; }
    public string? Instructions { get; set; }
    public bool IsVegetarian { get; set; }


    /// <summary>
    ///     Converts the current object of RecipeUpdateRequest into a new object of Recipe type
    /// </summary>
    /// <returns>Retrurns converted RecipeUpdateRequest as Recipe</returns>
    public Recipe ToRecipe()
    {
        return new Recipe
        {
            RecipeId = RecipeId,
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