using DapperApi.Data.Entity;
using DapperApi.Data.Interface;
using emsdemoapi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace emsdemoapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictsController : ControllerBase
    {
        private readonly IDistrict _district;
        public DistrictsController(IDistrict district)
        {
            _district = district;
        }

        [HttpGet]
        public IActionResult GetAllDistrict()
        {
            return Ok(_district.GetAllDistrict());
        }
        [HttpGet("{id}")]
        public IActionResult GetDistrictById(int id)
        {

            return Ok(_district.GetIDistrictById(id));
        }
        [HttpPost]
        public IActionResult AddDistrict(District district)
        {
            _district.AddDistrict(district);
            return Ok("District Added Successfully!");

        }

        [HttpPut]
        public IActionResult UpdateDistrict(District district)
        {
            _district.UpdateDistrict(district);
            return Ok("District Updated Successfully!");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDistrict(int id)
        {
            _district.DeleteDistrictById(id);
            return Ok("District Delete Succesfully!");
        }
    }
}