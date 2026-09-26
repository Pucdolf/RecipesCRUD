using AutoFixture;
using Cookbook.Core.Domain.Entities;
using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Core.DTO;
using Cookbook.Core.ServiceContracts;
using Cookbook.Core.Services;
using FluentAssertions;
using Moq;

namespace Cookbook.ServiceTests;

public class CountriesServiceTest
{
    private readonly ICountriesRepository _countriesRepository;
    private readonly Mock<ICountriesRepository> _countriesRepositoryMock;
    private readonly ICountriesService _countriesService;
    private readonly IFixture _fixture;

    public CountriesServiceTest()
    {
        _fixture = new Fixture();
        _countriesRepositoryMock = new Mock<ICountriesRepository>();
        _countriesRepository = _countriesRepositoryMock.Object;
        _countriesService = new CountriesService(_countriesRepository);
    }

    #region AddCountry

    //When CountryAddRequest is null, it should throw ArgumentNullException
    [Fact]
    public async Task AddCountry_CountryIsNull_ToBeArgumentNullException()
    {
        //Arrange
        CountryAddRequest? countryAddRequest = null;

        // Note: no repository mock needed here - AddCountry throws ArgumentNullException
        // before _countriesRepository is ever touched. Kept commented for now.
        // var country = _fixture.Build<Country>()
        //     .With(t => t.Recipes, null as List<Recipe>).Create();
        // _countriesRepositoryMock.Setup(t => t.AddCountry(It.IsAny<Country>())).ReturnsAsync(country);

        //Assert
        Func<Task> action = async () => await _countriesService.AddCountry(countryAddRequest);
        await action.Should().ThrowAsync<ArgumentNullException>();
    }


    //When the CountryName is null, it should throw ArgumentNull
    [Fact]
    public async Task AddCountry_CountryNameIsNull_ToBeArgumentException()
    {
        //Arrange
        var countryAddRequest = _fixture.Build<CountryAddRequest>()
            .With(t => t.CountryName, null as string)
            .Create();

        // Note: no repository mock needed here - AddCountry throws ArgumentException
        // before _countriesRepository is ever touched. Kept commented for now.
        // var country = _fixture.Build<Country>()
        //     .With(t => t.Recipes, null as List<Recipe>).Create();
        // _countriesRepositoryMock.Setup(t => t.AddCountry(It.IsAny<Country>())).ReturnsAsync(country);

        //Assert
        Func<Task> action = async () => await _countriesService.AddCountry(countryAddRequest);
        await action.Should().ThrowAsync<ArgumentException>();
    }

    //When the CountryName is duplicate, it should throw ArgumentException
    [Fact]
    public async Task AddCountry_CountryNameIsDuplicated_ToBeArgumentException()
    {
        //Arrange
        var countryName = _fixture.Create<string>();
        var countryAddRequest1 = _fixture.Build<CountryAddRequest>()
            .With(t => t.CountryName, countryName)
            .Create();
        var countryAddRequest2 = _fixture.Build<CountryAddRequest>()
            .With(t => t.CountryName, countryName)
            .Create();

        var country = countryAddRequest1.ToCountry();
        // Note: AddCountry's return value is discarded by the service, and this call
        // path never even reaches it once GetCountryByName reports a duplicate - these
        // three Setup(AddCountry...) calls are dead. Kept commented for now.
        // _countriesRepositoryMock.Setup(t => t.AddCountry(It.IsAny<Country>()))
        //     .ReturnsAsync(country);
        _countriesRepositoryMock.Setup(temp => temp.GetCountryByName(It.IsAny<string>()))
            .ReturnsAsync(null as Country);

        await _countriesService.AddCountry(countryAddRequest1);

        // _countriesRepositoryMock.Setup(t => t.AddCountry(It.IsAny<Country>())).ReturnsAsync(country);

        //Assert
        var action = async () =>
        {
            // _countriesRepositoryMock.Setup(temp => temp.AddCountry(It.IsAny<Country>()))
            //     .ReturnsAsync(country);
            _countriesRepositoryMock.Setup(temp => temp.GetCountryByName(It.IsAny<string>()))
                .ReturnsAsync(country);
            await _countriesService.AddCountry(countryAddRequest2);
        };

        await action.Should().ThrowAsync<ArgumentException>();
    }

    //When you supply proper country name, it should insert (add) the country to the existing list of countries
    [Fact]
    public async Task AddCountry_ProperCountryName_ToBeSuccessful()
    {
        //Arrange
        var countryAddRequest = _fixture.Create<CountryAddRequest>();
        var country = countryAddRequest.ToCountry();
        var countryResponseExpected = country.ToCountryResponse();

        // Note: AddCountry's return value is discarded by the service (it returns its
        // own locally built Country), so this mock is unused. Kept commented for now.
        // _countriesRepositoryMock.Setup(temp => temp.AddCountry(It.IsAny<Country>()))
        //     .ReturnsAsync(country);
        _countriesRepositoryMock.Setup(temp => temp.GetCountryByName(It.IsAny<string>()))
            .ReturnsAsync(null as Country);

        //Act
        var countryResponseFromAdd = await _countriesService.AddCountry(countryAddRequest);

        // CountryId is generated inside the service, so it can't be known in advance -
        // copy the actual id into the expected value before comparing the rest.
        countryResponseExpected.CountryId = countryResponseFromAdd.CountryId;

        //Assert
        countryResponseFromAdd.CountryId.Should().NotBe(Guid.Empty);
        countryResponseFromAdd.Should().BeEquivalentTo(countryResponseExpected);
    }

    #endregion

    #region GetAllCountries

    //The list of countries should be empty by default (before adding any countries)
    [Fact]
    public async Task GetAllCountries_ToBeEmptyList()
    {
        var countriesEmpty = new List<Country>();
        _countriesRepositoryMock.Setup(t => t.GetAllCountries()).ReturnsAsync(countriesEmpty);
        //Act
        var actualCountryResponseList = await _countriesService.GetAllCountries();
        //Assert
        actualCountryResponseList.Should().BeEmpty();
    }


    [Fact]
    public async Task GetAllCountries_ValidList_ToBeSuccessful()
    {
        //Arrange
        var countries = new List<Country>
        {
            _fixture.Build<Country>().With(t => t.Recipes, null as List<Recipe>).Create(),
            _fixture.Build<Country>().With(t => t.Recipes, null as List<Recipe>).Create()
        };

        var countryResponsesExpected = countries.Select(country => country.ToCountryResponse()).ToList();
        _countriesRepositoryMock.Setup(t => t.GetAllCountries()).ReturnsAsync(countries);

        //Act
        var actualCountriesResponseList = await _countriesService.GetAllCountries();

        //Assert
        actualCountriesResponseList.Should().BeEquivalentTo(countryResponsesExpected);
    }

    #endregion

    #region GetCountryById

    [Fact]
    //If we supply CountryId as null, it should return CountryResponse as null
    public async Task GetCountryById_CountryIdIsNull_ToBeNull()
    {
        //Arrange
        Guid? countryId = null;

        // Note: no repository mock needed here - GetCountryById returns null before
        // _countriesRepository is ever touched. Kept commented for now.
        // _countriesRepositoryMock.Setup(t => t.GetCountryById(It.IsAny<Guid>()))
        //     .ReturnsAsync(null as Country);
        //Act
        var countryResponse = await _countriesService.GetCountryById(countryId);
        //Assert
        countryResponse.Should().BeNull();
    }

    [Fact]
    //If we supply a valid country id, it should return the matching country details as CountryResponse object
    public async Task GetCountryById_CountryIsValid_ToBeSuccessful()
    {
        var country = _fixture.Build<Country>()
            .With(temp => temp.Recipes, null as List<Recipe>)
            .Create();
        var countryResponseExpected = country.ToCountryResponse();

        _countriesRepositoryMock.Setup(t => t.GetCountryById(It.IsAny<Guid>())).ReturnsAsync(country);
        var countryGetByIdResponse = await _countriesService.GetCountryById(country.CountryId);

        countryGetByIdResponse.Should().BeEquivalentTo(countryResponseExpected);
    }

    #endregion
}