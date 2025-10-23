using Dapper;
using DapperApi.Data.Entity;
using DapperApi.Data.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace emsdemoapi.Data.Services
{
    public class EmployeeService : IEmployee
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public EmployeeService(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("SqlCon");
        }

        public bool AddEmployee(Employee employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", employee.Name);
                parameters.Add("@Position", employee.Position);
                parameters.Add("@Salary", employee.Salary);


                connection.Execute("sp_AddEmployees",parameters, commandType: CommandType.StoredProcedure);

                return true;
            }
        }

        public bool DeleteEmployeeById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    "sp_DeleteEmployee",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                );
                return true;
            }
        }

        public List<Employee> GetAllEmployee()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var employees = connection.Query<Employee>("sp_GetAllEmployees", commandType: CommandType.StoredProcedure).ToList();
                return employees;
            }
        }

        public Employee GetEmployeeById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var employee = connection.QueryFirstOrDefault<Employee>(
                    "sp_GetEmployeeById",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                );
                return employee;
            }
        }

        public object GetEmployeesById(int id)
        {
            throw new NotImplementedException();
        }

        public bool UpdateEmployee(Employee employee)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", employee.Id);
                parameters.Add("@Name", employee.Name);

                connection.Execute("sp_UpdateEmployee", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }
    }
}
