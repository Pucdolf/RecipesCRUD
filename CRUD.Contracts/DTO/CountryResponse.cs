
using CRUD.Entities;

namespace CRUD.ServiceContracts.DTO;

/// <summary>
/// DTO class that is used as return type for most of CountryResponse methods
/// </summary>
public class CountryResponse
{
    public Guid CountryId { get; set; }
    public string? CountryName { get; set; }
}

public static class CountryExtenstions
{
    public static CountryResponse ToResponse(this Country country)
    {
        return new CountryResponse()
        {
            CountryId = country.CountryId,
            CountryName = country.CountryName
        };
    }
}