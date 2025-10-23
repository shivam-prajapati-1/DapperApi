using DapperApi.Data.Entity;

namespace DapperApi.Data.Interface
{
    public interface IDistrict
    {
        List<District> GetAllDistrict();
        District GetIDistrictById(int id);
        bool AddDistrict(District district);
        bool UpdateDistrict(District district);
        bool DeleteDistrictById(int id);
    }
}
