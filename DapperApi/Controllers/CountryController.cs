using DapperApi.Data.Entity;
using DapperApi.Data.Interface;
using Microsoft.AspNetCore.Mvc;

namespace emsdemoapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountry _country;
        public CountriesController(ICountry country)
        {
            _country = country;
        }

        [HttpGet]
        public IActionResult GetAllCountry()
        {
            return Ok(_country.GetAllCountry());
        }

        [HttpGet("{id}")]
        public IActionResult GetCountryById(int id)
        {
            return Ok(_country.GetCountryById(id));
        }

        [HttpPost]
        public IActionResult AddCountry(Country country)
        {
            _country.AddCountry(country);
            return Ok("Country Added Successfully!");
        }

        [HttpPut]
        public IActionResult UpdateCountry(Country country)
        {
            _country.UpdateCountry(country);
            return Ok("Country Updated Successfully!");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCountry(int id)
        {
            _country.DeleteCountryById(id);
            return Ok("Country Delete Successfully!");
        }
    }
}