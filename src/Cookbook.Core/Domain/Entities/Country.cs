using System.ComponentModel.DataAnnotations;

namespace Cookbook.Core.Domain.Entities;

/// <summary>
///     Domain Model for Country
/// </summary>
public class Country
{
    [Key] public Guid CountryId { get; set; }
    public string? CountryName { get; set; }
    public virtual ICollection<Recipe>? Recipes { get; set; }
}