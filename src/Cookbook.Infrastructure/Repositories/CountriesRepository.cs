using Cookbook.Core.Domain.Entities;
using Cookbook.Core.Domain.RepositoryContracts;
using Cookbook.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Infrastructure.Repositories;

//TODO Create Unit of Work for SaveChangesAsync
public class CountriesRepository : ICountriesRepository
{
    private readonly AppDbContext _dbContext;

    public CountriesRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Country> AddCountry(Country country)
    {
        await _dbContext.Countries.AddAsync(country);
        await _dbContext.SaveChangesAsync();
        return country;
    }

    public async Task<List<Country>> GetAllCountries()
    {
        var countries = await _dbContext.Countries.ToListAsync();
        return countries;
    }

    public async Task<Country?> GetCountryById(Guid id)
    {
        var country = await _dbContext.Countries
            .FirstOrDefaultAsync(country => country.CountryId == id);
        return country;
    }

    public async Task<Country?> GetCountryByName(string name)
    {
        var country = await _dbContext.Countries
            .FirstOrDefaultAsync(country => country.CountryName == name);
        return country;
    }
}