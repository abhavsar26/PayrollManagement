using PayrollManagement.DTOs;

namespace PayrollManagement.Repositories
{
    public interface IPayrollRepository
    {
        Task RunPayrollAsync(
            int month,
            int year);

        Task<IEnumerable<PayrollResult>>
            GetPayrollAsync(
                int month,
                int year);

        Task<PayrollResult>
            GetPayslipAsync(
                int runId,
                int employeeId);
    }
}
