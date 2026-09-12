using CRUD.ServicesContracts.DTO;
using Microsoft.AspNetCore.Http;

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

    /// <summary>
    ///     Returns all countries
    /// </summary>
    /// <returns>Returns all countries as a list of CountryResponse objects</returns>
    Task<List<CountryResponse>> GetAllCountries();

    /// <summary>
    ///     Returns country object based on the given country id
    /// </summary>
    /// <param name="countryId">CountryID (guid) to search</param>
    /// <returns>Matching country as CountryResponse type, or null if not found</returns>
    Task<CountryResponse?> GetCountryById(Guid? countryId);

    /// <summary>
    ///     Uploads countries from excel file into database
    /// </summary>
    /// <param name="formFile">Excel file with list of countries</param>
    /// <returns>Returns number of countries added</returns>
    Task<int> UploadCountriesFromExcelFile(IFormFile formFile);
}