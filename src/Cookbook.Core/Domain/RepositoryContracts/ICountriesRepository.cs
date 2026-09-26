using Cookbook.Core.Domain.Entities;

namespace Cookbook.Core.Domain.RepositoryContracts;

/// <summary>
/// </summary>
public interface ICountriesRepository
{
    /// <summary>
    /// </summary>
    Task<Country> AddCountry(Country country);

    /// <summary>
    /// </summary>
    /// <returns></returns>
    Task<List<Country>> GetAllCountries();

    /// <summary>
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<Country?> GetCountryById(Guid id);

    /// <summary>
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    Task<Country?> GetCountryByName(string name);
}