namespace CRUD.Entities;

/// <summary>
///     Domain Model for Recipe
/// </summary>
public class Recipe
{
    public Guid RecipeId { get; set; }
    public string? RecipeName { get; set; }
    public string? AuthorMail { get; set; }
    public DateTime? PublishedOn { get; set; }
    public string? Difficulty { get; set; }
    public Guid? CountryId { get; set; }
    public string? Instructions { get; set; }
    public bool IsVegetarian { get; set; }
}