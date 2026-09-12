using CRUD.Entities;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace CRUD.Services;

/// <summary>
///     Implements ICountriesService business logic for manipulating Country entities, backed by AppDbContext
/// </summary>
public class CountriesService : ICountriesService
{
    private readonly AppDbContext _appDbContext;

    /// <summary>
    ///     Creates a new CountriesService using the given database context
    /// </summary>
    /// <param name="appDbContext">Database context used to read and write Country entities</param>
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

    /// <summary>
    ///     Uploads countries from an Excel file into the database
    /// </summary>
    /// <param name="formFile">Excel file with a "Countries" worksheet, country names in column A starting row 2</param>
    /// <returns>Returns the number of new countries inserted (existing names are skipped)</returns>
    public async Task<int> UploadCountriesFromExcelFile(IFormFile formFile)
    {
        var memoryStream = new MemoryStream();
        await formFile.CopyToAsync(memoryStream);
        var countriesInserted = 0;

        using (var excelPackage = new ExcelPackage(memoryStream))
        {
            var worksheet = excelPackage.Workbook.Worksheets["Countries"];

            var rowCount = worksheet.Dimension.Rows;
            for (var i = 2; i <= rowCount; i++)
            {
                var cellValue = Convert.ToString(worksheet.Cells[i, 1].Value);
                if (!string.IsNullOrEmpty(cellValue))
                {
                    var countryName = cellValue;
                    if (!_appDbContext.Countries.Any(country => country.CountryName == countryName))
                    {
                        Country country = new() { CountryName = countryName };
                        await _appDbContext.AddAsync(country);
                        await _appDbContext.SaveChangesAsync();
                        countriesInserted++;
                    }
                }
            }
        }

        return countriesInserted;
    }


    /// <summary>
    ///     Adds a country object to the list of countries
    /// </summary>
    /// <param name="countryAddRequest">Country object to add</param>
    /// <returns>Returns the country object after adding it (including newly generated country id)</returns>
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