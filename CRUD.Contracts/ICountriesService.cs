using CRUD.ServicesContracts.DTO;

namespace CRUD.ServicesContracts;

/// <summary>
///     Represents business logic for manipulating Country entity
/// </summary>
public interface ICountriesService
{
    /// <summary>
    ///     Adds a country object to the list of countries
    /// </summary>
    /// <param name="countryAddRequest">Country object to add</param>
    /// <returns>Returns the country object after adding it (including newly generated country id)</returns>
    Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest);

    Task<List<CountryResponse>> GetAllCountries();

    Task<CountryResponse?> GetCountryById(Guid? countryId);
}