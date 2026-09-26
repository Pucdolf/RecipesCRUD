using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.Core.Domain.Entities;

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
    [ForeignKey("CountryId")] public virtual Country? Country { get; set; }
    [StringLength(500)] public string? Instructions { get; set; }
    public bool IsVegetarian { get; set; }
    public string? RecipeCode { get; set; }

    public override string ToString()
    {
        return $"RecipeId: {RecipeId} " +
               $"RecipeName: {RecipeName} " +
               $"AuthorMail:{AuthorMail} " +
               $"PublishedOn: {PublishedOn} " +
               $"Difficulty: {Difficulty} " +
               $"CountryId: {CountryId} " +
               $"CountryName: {Country?.CountryName} " +
               $"IsVegetarian: {IsVegetarian} ";
    }
}