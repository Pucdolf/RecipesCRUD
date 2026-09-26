using Cookbook.Core.Domain.Entities;

namespace Cookbook.Core.DTO;

/// <summary>
///     DTO class for adding new Country
/// </summary>
public class CountryAddRequest
{
    public string? CountryName { get; set; }

    /// <summary>
    ///     Converts the current object of CountryAddRequest into a new object of Country type
    /// </summary>
    /// <returns>Returns converted CountryAddRequest as Country</returns>
    public Country ToCountry()
    {
        return new Country { CountryName = CountryName };
    }
}