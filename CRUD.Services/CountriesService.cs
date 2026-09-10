using CRUD.Entities;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Services;

public class CountriesService : ICountriesService
{
    private readonly AppDbContext _appDbContext;

    public CountriesService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    /// <summary>
    ///     Returns country object based on the given country id
    /// </summary>
    /// <param name="countryId">CountryID (guid) to search</param>
    /// <returns>Matching country as CountryResponse type</returns>
    public async Task<CountryResponse?> GetCountryById(Guid? countryId)
    {
        if (countryId is null) return null;
        var country = await _appDbContext.Countries
            .FirstOrDefaultAsync(country => country.CountryId == countryId);

        return country?.ToCountryResponse();
    }

    public async Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest)
    {
        if (countryAddRequest is null) throw new ArgumentNullException(nameof(countryAddRequest));

        if (countryAddRequest.CountryName is null)
            throw new ArgumentException("Country name cannot be null", nameof(countryAddRequest));

        if (await _appDbContext.Countries
                .AnyAsync(country => country.CountryName == countryAddRequest.CountryName))
            throw new ArgumentException("Given name of the country already exists",
                nameof(countryAddRequest));

        var country = countryAddRequest.ToCountry();

        country.CountryId = Guid.NewGuid();

        await _appDbContext.Countries.AddAsync(country);
        await _appDbContext.SaveChangesAsync();

        return country.ToCountryResponse();
    }

    /// <summary>
    ///     Returns all countries from the list
    /// </summary>
    /// <returns>All countries fom the list as IReadOnlyList of CountryResponse </returns>
    public async Task<List<CountryResponse>> GetAllCountries()
    {
        return await _appDbContext.Countries
            .Select(country => country.ToCountryResponse()).ToListAsync();
    }
}