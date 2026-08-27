using CRUD.Entities;

namespace CRUD.ServicesContracts.DTO;

/// <summary>
/// DTO class that is used as return type for most of CountryResponse methods
/// </summary>
public class CountryResponse
{
    public Guid CountryId { get; set; }
    public string? CountryName { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (obj.GetType() != typeof(CountryResponse)) return false;
        return obj is CountryResponse countryResponse &&
               CountryId == countryResponse.CountryId &&
               CountryName == countryResponse.CountryName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CountryId, CountryName);
    }
}

public static class CountryExtenstions
{
    //Converts from Country object to CountryResponse object
    public static CountryResponse ToCountryResponse(this Country country)
    {
        return new CountryResponse()
        {
            CountryId = country.CountryId,
            CountryName = country.CountryName
        };
    }
}