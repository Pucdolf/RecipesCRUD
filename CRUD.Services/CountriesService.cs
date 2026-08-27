using CRUD.Contracts;
using CRUD.Entities;
using CRUD.ServicesContracts.DTO;

namespace CRUD.ServicesContracts
{
    public class CountriesService : ICountriesService
    {
        private readonly List<Country> _countries;

        public CountriesService()
        {
            _countries = new List<Country>();
        }

        public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
        {
            if (countryAddRequest is null)
            {
                throw new ArgumentNullException(nameof(countryAddRequest));
            }

            if (countryAddRequest.CountryName is null)
            {
                throw new ArgumentException(nameof(countryAddRequest.CountryName));
            }

            if (_countries.Any(country => country.CountryName == countryAddRequest.CountryName))
            {
                throw new ArgumentException("Given name of the country already exists",
                    nameof(countryAddRequest.CountryName));
            }

            var country = countryAddRequest.ToCountry();

            country.CountryId = Guid.NewGuid();

            _countries.Add(country);

            return country.ToCountryResponse();
        }

        /// <summary>
        /// Returns all countries from the list
        /// </summary>
        /// <returns>All countries fom the list as IReadOnlyList of CountryResponse </returns>
        public List<CountryResponse> GetAllCountries()
        {
            return _countries.Select(country => country.ToCountryResponse()).ToList();
        }

        /// <summary>
        /// Returns country object based on the given country id
        /// </summary>
        /// <param name="countryId">CountryID (guid) to search</param>
        /// <returns>Matching country as CountryResponse type</returns>
        public CountryResponse? GetCountryById(Guid? countryId)
        {
            if (countryId is null) return null;
            var country = _countries.FirstOrDefault(country => country.CountryId == countryId);

            if (country is null) return null;
            return country.ToCountryResponse();
        }
    }
}