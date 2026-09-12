using AutoFixture;
using CRUD.Entities;
using CRUD.Services;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using EntityFrameworkCoreMock;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Tests;

public class CountriesServiceTest
{
    private readonly ICountriesService _countriesService;
    private readonly IFixture _fixture;

    public CountriesServiceTest()
    {
        _fixture = new Fixture();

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
        // await Assert.ThrowsAsync<ArgumentNullException>
        Func<Task> action = async () => await _countriesService.AddCountry(countryAddRequest);
        await action.Should().ThrowAsync<ArgumentNullException>();
    }


    //When the CountryName is null, it should throw ArgumentNull

    [Fact]
    public async Task AddCountry_CountryNameIsNull()
    {
        //Arrange
        var countryAddRequest = _fixture.Build<CountryAddRequest>()
            .With(t => t.CountryName, null as string)
            .Create();

        //Assert
        // await Assert.ThrowsAsync<ArgumentException>
        Func<Task> action = async () => await _countriesService.AddCountry(countryAddRequest);
        await action.Should().ThrowAsync<ArgumentException>();
    }

    //When the CountryName is duplicate, it should throw ArgumentException
    [Fact]
    public async Task AddCountry_CountryNameIsDuplicated()
    {
        //Arrange
        var countryName = _fixture.Create<string>();
        var countryAddRequest1 = _fixture.Build<CountryAddRequest>()
            .With(t => t.CountryName, countryName)
            .Create();
        var countryAddRequest2 = _fixture.Build<CountryAddRequest>()
            .With(t => t.CountryName, countryName)
            .Create();

        //Assert
        // await Assert.ThrowsAsync<ArgumentException>
        var action = async () =>
        {
            await _countriesService.AddCountry(countryAddRequest1);
            await _countriesService.AddCountry(countryAddRequest2);
        };

        await action.Should().ThrowAsync<ArgumentException>();
    }

    //When you supply proper country name, it should insert (add) the country to the existing lsit of countries
    [Fact]
    public async Task AddCountry_ProperCountryName()
    {
        //Arrange
        var countryAddRequest = _fixture.Create<CountryAddRequest>();

        //Act
        var countryResponse = await _countriesService.AddCountry(countryAddRequest);
        var countriesFromGetAllCountries = await _countriesService.GetAllCountries();

        //Assert
        // Assert.True(countryResponse.CountryId != Guid.Empty);
        countryResponse.CountryId.Should().NotBe(Guid.Empty);
        // Assert.Contains(countryResponse, countriesFromGetAllCountries);
        countriesFromGetAllCountries.Should().Contain(countryResponse);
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
        // Assert.Empty(actualCountryResponseList);
        actualCountryResponseList.Should().BeEmpty();
    }


    [Fact]
    public async Task GetAll_AddFewCountries()
    {
        //Arrange
        var countriesRequestList = new List<CountryAddRequest>
        {
            _fixture.Create<CountryAddRequest>(),
            _fixture.Create<CountryAddRequest>()
        };

        //Act

        List<CountryResponse> countriesResponseList = new();
        foreach (var countryRequest in countriesRequestList)
            countriesResponseList.Add(await _countriesService.AddCountry(countryRequest));

        var actualCountriesResponseList = await _countriesService.GetAllCountries();

        // //Assert
        // foreach (var expectedCountry in countriesResponseList)
        //     Assert.Contains(expectedCountry, actualCountriesResponseList);
        actualCountriesResponseList.Should().BeEquivalentTo(countriesRequestList);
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
        // Assert.Null(countryResponse);
        countryResponse.Should().BeNull();
    }

    [Fact]
    //If we supply a valid country id, it should return the matching country details as CountryResponse object
    public async Task GetCountryById_CountryIsValid()
    {
        var countryAddRequest = _fixture.Create<CountryAddRequest>();
        var countryAddResponse = await _countriesService.AddCountry(countryAddRequest);

        var countryId = countryAddResponse.CountryId;
        var countryGetByIdResponse = await _countriesService.GetCountryById(countryId);

        // Assert.Equal(countryAddResponse, countryGetByIdResponse);
        countryGetByIdResponse.Should().BeEquivalentTo(countryAddResponse);
    }

    #endregion
}