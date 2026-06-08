using PayrollManagement.Models;

namespace PayrollManagement.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetEmployeesAsync();
    }
}
