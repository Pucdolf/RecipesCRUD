using CRUD.Contracts;
using CRUD.ServiceContracts.DTO;
using CRUD.ServicesContracts;

namespace CRUD.Tests;

public class CountriesServiceTest
{
    private readonly ICountriesService _countriesService;

    public CountriesServiceTest()
    {
        _countriesService = new CountriesService();
    }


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
        CountryAddRequest? countryAddRequest = new CountryAddRequest()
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
        CountryAddRequest? countryAddRequest1 = new CountryAddRequest()
        {
            CountryName = "Poland"
        };
        CountryAddRequest? countryAddRequest2 = new CountryAddRequest()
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
        CountryAddRequest? countryAddRequest = new CountryAddRequest()
        {
            CountryName = "Japan"
        };

        //Act
        CountryResponse countryResponse = _countriesService.AddCountry(countryAddRequest);

        //Assert
        Assert.True(countryResponse.CountryId != Guid.Empty);

    }
}