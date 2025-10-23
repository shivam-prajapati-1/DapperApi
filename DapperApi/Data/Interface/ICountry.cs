using DapperApi.Data.Entity;
using System.Diagnostics.Metrics;

namespace DapperApi.Data.Interface
{
    public interface ICountry
    {
        List<Country> GetAllCountry();
        Country GetCountryById(int id);
        bool AddCountry(Country countrye);
        bool UpdateCountry(Country country);
        bool DeleteCountryById(int id);
    }
}
