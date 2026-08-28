using CRUD.ServicesContracts.DTO;

namespace CRUD.ServicesContracts;

/// <summary>
/// Represents business logic for manipulating Country entity
/// </summary>
public interface ICountriesService
{
    /// <summary>
    /// Adds a country object to the list of countries
    /// </summary>
    /// <param name="countryAddRequest">Country object to add</param>
    /// <returns>Returns the country object after adding it (including newly generated country id)</returns>
    CountryResponse AddCountry(CountryAddRequest? countryAddRequest);

    List<CountryResponse> GetAllCountries();

    CountryResponse? GetCountryById(Guid? countryId);
}