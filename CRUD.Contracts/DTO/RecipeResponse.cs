using CRUD.Entities;
using CRUD.ServicesContracts.Enums;

namespace CRUD.ServicesContracts.DTO;

/// <summary>
///     Represents DTO class that is used as return type of most methods of Recipe Service
/// </summary>
public class RecipeResponse
{
    public Guid RecipeId { get; set; }
    public string? RecipeName { get; set; }
    public string? AuthorMail { get; set; }
    public DateTime? PublishedOn { get; set; }
    public int? DaysSincePublished { get; set; }
    public string? Difficulty { get; set; }
    public Guid? CountryId { get; set; }
    public string? CountryName { get; set; }
    public string? Instructions { get; set; }
    public bool IsVegetarian { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (obj.GetType() != typeof(RecipeResponse)) return false;
        return obj is RecipeResponse response &&
               RecipeId == response.RecipeId &&
               RecipeName == response.RecipeName &&
               AuthorMail == response.AuthorMail &&
               PublishedOn == response.PublishedOn &&
               Difficulty == response.Difficulty &&
               CountryId == response.CountryId &&
               Instructions == response.Instructions &&
               IsVegetarian == response.IsVegetarian;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public override string ToString()
    {
        return $"RecipeId: {RecipeId}, " +
               $"RecipeName: {RecipeName}, " +
               $"AuthorMail:  {AuthorMail}, " +
               $"PublishedOn: {PublishedOn?.ToString("dd MM yyyy")}, " +
               $"Difficulty: {Difficulty}, " +
               $"CountryName: {CountryName}, " +
               $"Instructions: {Instructions}, " +
               $"IsVegetarian: {IsVegetarian}, ";
    }

    /// <summary>
    ///     Converts the current object of RecipeResponse into a new object of RecipeUpdateRequest type
    /// </summary>
    /// <returns>Returns converted RecipeResponse as RecipeUpdateRequest</returns>
    public RecipeUpdateRequest ToRecipeUpdateRequest()
    {
        return new RecipeUpdateRequest
        {
            RecipeId = RecipeId,
            RecipeName = RecipeName,
            AuthorMail = AuthorMail,
            PublishedOn = PublishedOn,
            Difficulty = (DifficultyOptions)Enum.Parse(
                typeof(DifficultyOptions), Difficulty ?? "", true),
            CountryId = CountryId,
            Instructions = Instructions,
            IsVegetarian = IsVegetarian
        };
    }
}

public static class RecipeExtensions
{
    /// <summary>
    ///     An extension method to convert an object of Recipe class into RcipeResponse class
    /// </summary>
    /// <param name="recipe">The Recipe object to convert</param>
    /// <returns>Returns the converted RecipeResponse object</returns>
    public static RecipeResponse ToRecipeResponse(this Recipe recipe)
    {
        return new RecipeResponse
        {
            RecipeId = recipe.RecipeId,
            RecipeName = recipe.RecipeName,
            AuthorMail = recipe.AuthorMail,
            PublishedOn = recipe.PublishedOn,
            Difficulty = recipe.Difficulty,
            CountryId = recipe.CountryId,
            Instructions = recipe.Instructions,
            IsVegetarian = recipe.IsVegetarian,
            DaysSincePublished = recipe.PublishedOn.HasValue
                ? (int)(DateTime.UtcNow - recipe.PublishedOn.Value).TotalDays
                : null,
            CountryName = recipe.Country?.CountryName
        };
    }
}