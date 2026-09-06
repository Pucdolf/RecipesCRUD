using CRUD.Entities;
using CRUD.Services;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Tests;

public class CountriesServiceTest
{
    private readonly ICountriesService _countriesService;

    public CountriesServiceTest()
    {
        _countriesService = new CountriesService(
            new AppDbContext(
                new DbContextOptionsBuilder(new DbContextOptions<AppDbContext>()).Options));
    }

    #region AddCountry

    //When CountryAddRequest is null, it should throw ArgumentNullException
    [Fact]
    public void AddCountry_CountryIsNull()
    {
        //Arrange
        CountryAddRequest? countryAddRequest = null;

        //Assert
        Assert.Throws<ArgumentNullException>(() =>
        {
            //Act
            _countriesService.AddCountry(countryAddRequest);
        });
    }


    //When the CountryName is null, it should throw ArgumentNull

    [Fact]
    public void AddCountry_CountryNameIsNull()
    {
        //Arrange
        var countryAddRequest = new CountryAddRequest
        {
            CountryName = null
        };

        //Assert
        Assert.Throws<ArgumentException>(() =>
        {
            //Act
            _countriesService.AddCountry(countryAddRequest);
        });
    }

    //When the CountryName is duplicate, it should throw ArgumentException
    [Fact]
    public void AddCountry_CountryNameIsDuplicated()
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
        Assert.Throws<ArgumentException>(() =>
        {
            //Act
            _countriesService.AddCountry(countryAddRequest1);
            _countriesService.AddCountry(countryAddRequest2);
        });
    }

    //When you supply proper country name, it should insert (add) the country to the existing lsit of countries
    [Fact]
    public void AddCountry_ProperCountryName()
    {
        //Arrange
        var countryAddRequest = new CountryAddRequest
        {
            CountryName = "Japan"
        };

        //Act
        var countryResponse = _countriesService.AddCountry(countryAddRequest);
        var countriesFromGetAllCountries = _countriesService.GetAllCountries();

        //Assert
        Assert.True(countryResponse.CountryId != Guid.Empty);
        Assert.Contains(countryResponse, countriesFromGetAllCountries);
    }

    #endregion

    #region GetAllCountries

    //The list of countries should be empty by default (before adding any countries)
    [Fact]
    public void GetAll_EmptyList()
    {
        //Act
        var actual_country_response_list = _countriesService.GetAllCountries();
        //Assert
        Assert.Empty(actual_country_response_list);
    }


    [Fact]
    public void GetAll_AddFewCountries()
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
            countriesResponseList.Add(_countriesService.AddCountry(countryRequest));

        var actualCountriesResponseList = _countriesService.GetAllCountries();

        //Assert
        foreach (var expectedCountry in countriesResponseList)
            Assert.Contains(expectedCountry, actualCountriesResponseList);
    }

    #endregion

    #region GetCountryById

    [Fact]
    //If we supply CountryId as null, it should return CountryResponse as null
    public void GetCountryById_CountryIdIsNull()
    {
        //Arrange
        Guid? CountryId = null;
        //Act
        var countryResponse = _countriesService.GetCountryById(CountryId);
        //Assert
        Assert.Null(countryResponse);
    }

    [Fact]
    //If we supply a valid country id, it should return the matching country details as CountryResponse object
    public void GetCountryById_CountryIsValid()
    {
        var countryAddRequest = new CountryAddRequest { CountryName = "Poland" };
        var countryAddResponse = _countriesService.AddCountry(countryAddRequest);

        var countryId = countryAddResponse.CountryId;
        var countryGetByIdResponse = _countriesService.GetCountryById(countryId);

        Assert.Equal(countryAddResponse, countryGetByIdResponse);
    }

    #endregion
}