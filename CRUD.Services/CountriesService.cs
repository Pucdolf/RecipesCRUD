using CRUD.Entities;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;

namespace CRUD.Services;

public class CountriesService : ICountriesService
{
    private readonly AppDbContext _appDbContext;

    public CountriesService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
    {
        if (countryAddRequest is null) throw new ArgumentNullException(nameof(countryAddRequest));

        if (countryAddRequest.CountryName is null)
            throw new ArgumentException("Country name cannot be null", nameof(countryAddRequest));

        if (_appDbContext.Countries
            .Any(country => country.CountryName == countryAddRequest.CountryName))
            throw new ArgumentException("Given name of the country already exists",
                nameof(countryAddRequest));

        var country = countryAddRequest.ToCountry();

        country.CountryId = Guid.NewGuid();

        _appDbContext.Countries.Add(country);
        _appDbContext.SaveChanges();

        return country.ToCountryResponse();
    }

    /// <summary>
    ///     Returns all countries from the list
    /// </summary>
    /// <returns>All countries fom the list as IReadOnlyList of CountryResponse </returns>
    public List<CountryResponse> GetAllCountries()
    {
        return _appDbContext.Countries.Select(country => country.ToCountryResponse()).ToList();
    }

    /// <summary>
    ///     Returns country object based on the given country id
    /// </summary>
    /// <param name="countryId">CountryID (guid) to search</param>
    /// <returns>Matching country as CountryResponse type</returns>
    public CountryResponse? GetCountryById(Guid? countryId)
    {
        if (countryId is null) return null;
        var country = _appDbContext.Countries
            .FirstOrDefault(country => country.CountryId == countryId);

        if (country is null) return null;
        return country.ToCountryResponse();
    }
}