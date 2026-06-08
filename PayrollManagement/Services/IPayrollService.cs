using PayrollManagement.DTOs;

namespace PayrollManagement.Services
{
    public interface IPayrollService
    {
        Task RunPayrollAsync(int month, int year);

        Task<IEnumerable<PayrollResult>>
            GetPayrollAsync(int month, int year);

        Task<PayrollResult>
            GetPayslipAsync(
                int runId,
                int employeeId);
    }
}
