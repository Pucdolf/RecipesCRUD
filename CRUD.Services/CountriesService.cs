using CRUD.Entities;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;

namespace CRUD.Services;

public class CountriesService : ICountriesService
{
    private readonly List<Country> _countries;

    public CountriesService(bool initialize = true)
    {
        _countries = new List<Country>();
        if (initialize)
            _countries.AddRange(new List<Country>
            {
                new()
                {
                    CountryId = Guid.Parse("6B9E8CCF-DCBC-41F5-BEC7-68DE05A454C3"),
                    CountryName = "United States"
                },
                new()
                {
                    CountryId = Guid.Parse("72449307-C8D7-4800-B940-B6420F31ADF4"),
                    CountryName = "Poland"
                },
                new()
                {
                    CountryId = Guid.Parse("3078BCA4-500E-444F-A3E8-4A8EC14B76A6"),
                    CountryName = "Japan"
                },
                new()
                {
                    CountryId = Guid.Parse("ABCD7DC4-578C-4A02-85CC-A83F74C8CB6F"),
                    CountryName = "France"
                },
                new()
                {
                    CountryId = Guid.Parse("10CC6EB0-458D-43AF-B094-A4D0EEFDD3C1"),
                    CountryName = "Italy"
                }
            }); 
    }

    public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
    {
        if (countryAddRequest is null) throw new ArgumentNullException(nameof(countryAddRequest));

        if (countryAddRequest.CountryName is null)
            throw new ArgumentException("Country name cannot be null", nameof(countryAddRequest));

        if (_countries.Any(country => country.CountryName == countryAddRequest.CountryName))
            throw new ArgumentException("Given name of the country already exists",
                nameof(countryAddRequest));

        var country = countryAddRequest.ToCountry();

        country.CountryId = Guid.NewGuid();

        _countries.Add(country);

        return country.ToCountryResponse();
    }

    /// <summary>
    ///     Returns all countries from the list
    /// </summary>
    /// <returns>All countries fom the list as IReadOnlyList of CountryResponse </returns>
    public List<CountryResponse> GetAllCountries()
    {
        return _countries.Select(country => country.ToCountryResponse()).ToList();
    }

    /// <summary>
    ///     Returns country object based on the given country id
    /// </summary>
    /// <param name="countryId">CountryID (guid) to search</param>
    /// <returns>Matching country as CountryResponse type</returns>
    public CountryResponse? GetCountryById(Guid? countryId)
    {
        if (countryId is null) return null;
        var country = _countries.FirstOrDefault(country => country.CountryId == countryId);

        if (country is null) return null;
        return country.ToCountryResponse();
    }
}