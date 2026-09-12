using CRUD.Entities;
using CRUD.Services;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Tests;

public class CountriesServiceTest
{
    private readonly ICountriesService _countriesService;

    public CountriesServiceTest()
    {
        var countriesInitialData = new List<Country>();
        var dbContextMock = new DbContextMock<AppDbContext>(
            new DbContextOptionsBuilder<AppDbContext>().Options);
        var dbContext = dbContextMock.Object;
        dbContextMock.CreateDbSetMock(t => t.Countries, countriesInitialData);

        _countriesService = new CountriesService(dbContext);
    }

    #region AddCountry

    //When CountryAddRequest is null, it should throw ArgumentNullException
    [Fact]
    public async Task AddCountry_CountryIsNull()
    {
        //Arrange
        CountryAddRequest? countryAddRequest = null;

        //Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            //Act
            await _countriesService.AddCountry(countryAddRequest);
        });
    }


    //When the CountryName is null, it should throw ArgumentNull

    [Fact]
    public async Task AddCountry_CountryNameIsNull()
    {
        //Arrange
        var countryAddRequest = new CountryAddRequest
        {
            CountryName = null
        };

        //Assert
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            //Act
            await _countriesService.AddCountry(countryAddRequest);
        });
    }

    //When the CountryName is duplicate, it should throw ArgumentException
    [Fact]
    public async Task AddCountry_CountryNameIsDuplicated()
    {
        //Arrange
        var countryAddRequest1 = new CountryAddRequest
        {
            CountryName = "Poland"
        };
        var countryAddRequest2 = new CountryAddRequest
        {
            CountryName = "Poland"
        };

        //Assert
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            //Act
            await _countriesService.AddCountry(countryAddRequest1);
            await _countriesService.AddCountry(countryAddRequest2);
        });
    }

    //When you supply proper country name, it should insert (add) the country to the existing lsit of countries
    [Fact]
    public async Task AddCountry_ProperCountryName()
    {
        //Arrange
        var countryAddRequest = new CountryAddRequest
        {
            CountryName = "Japan"
        };

        //Act
        var countryResponse = await _countriesService.AddCountry(countryAddRequest);
        var countriesFromGetAllCountries = await _countriesService.GetAllCountries();

        //Assert
        Assert.True(countryResponse.CountryId != Guid.Empty);
        Assert.Contains(countryResponse, countriesFromGetAllCountries);
    }

    #endregion

    #region GetAllCountries

    //The list of countries should be empty by default (before adding any countries)
    [Fact]
    public async Task GetAll_EmptyList()
    {
        //Act
        var actualCountryResponseList = await _countriesService.GetAllCountries();
        //Assert
        Assert.Empty(actualCountryResponseList);
    }


    [Fact]
    public async Task GetAll_AddFewCountries()
    {
        //Arrange
        var countriesRequestList = new List<CountryAddRequest>
        {
            new() { CountryName = "Poland" },
            new() { CountryName = "Japan" }
        };

        //Act

        List<CountryResponse> countriesResponseList = new();
        foreach (var countryRequest in countriesRequestList)
            countriesResponseList.Add(await _countriesService.AddCountry(countryRequest));

        var actualCountriesResponseList = await _countriesService.GetAllCountries();

        //Assert
        foreach (var expectedCountry in countriesResponseList)
            Assert.Contains(expectedCountry, actualCountriesResponseList);
    }

    #endregion

    #region GetCountryById

    [Fact]
    //If we supply CountryId as null, it should return CountryResponse as null
    public async Task GetCountryById_CountryIdIsNull()
    {
        //Arrange
        Guid? countryId = null;
        //Act
        var countryResponse = await _countriesService.GetCountryById(countryId);
        //Assert
        Assert.Null(countryResponse);
    }

    [Fact]
    //If we supply a valid country id, it should return the matching country details as CountryResponse object
    public async Task GetCountryById_CountryIsValid()
    {
        var countryAddRequest = new CountryAddRequest { CountryName = "Poland" };
        var countryAddResponse = await _countriesService.AddCountry(countryAddRequest);

        var countryId = countryAddResponse.CountryId;
        var countryGetByIdResponse = await _countriesService.GetCountryById(countryId);

        Assert.Equal(countryAddResponse, countryGetByIdResponse);
    }

    #endregion
}