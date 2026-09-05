using System.ComponentModel.DataAnnotations;

namespace CRUD.Entities;

/// <summary>
///     Domain Model for Recipe
/// </summary>
public class Recipe
{
    [Key] public Guid RecipeId { get; set; }
    [StringLength(40)] public string? RecipeName { get; set; }
    [StringLength(40)] public string? AuthorMail { get; set; }
    public DateTime? PublishedOn { get; set; }
    [StringLength(10)] public string? Difficulty { get; set; }
    public Guid? CountryId { get; set; }
    public Country Country { get; set; }
    [StringLength(500)] public string? Instructions { get; set; }
    public bool IsVegetarian { get; set; }
}