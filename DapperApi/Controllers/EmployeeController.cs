using DapperApi.Data.Entity;
using DapperApi.Data.Interface;
using Microsoft.AspNetCore.Mvc;

namespace emsdemoapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployee _employee;

        public EmployeesController(IEmployee employee)
        {
            _employee = employee;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = _employee.GetAllEmployee();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _employee.GetEmployeesById(id);
            if (employee == null)
                return NotFound("Employee not found");
            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            _employee.AddEmployee(employee);
            return Ok("Employee added successfully!");
        }

        [HttpPut]
        public IActionResult UpdateEmployee(Employee employee)
        {
            _employee.UpdateEmployee(employee);
            return Ok("Employee updated successfully!");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            _employee.DeleteEmployeeById(id);
            return Ok("Employee deleted successfully!");
        }
    }
}
