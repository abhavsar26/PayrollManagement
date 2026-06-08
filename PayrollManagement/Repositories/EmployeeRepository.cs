using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PayrollManagement.Models;

namespace PayrollManagement.Repositories
{
    public class EmployeeRepository: IEmployeeRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeeRepository(IConfiguration configuration)
        {
            _configuration = configuration;
          

        }

        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(); // ✅ async open instead of sync Open()
            return await connection.QueryAsync<Employee>("SELECT * FROM Employees"); // ✅ Dapper handles the rest
        }

    }
}
