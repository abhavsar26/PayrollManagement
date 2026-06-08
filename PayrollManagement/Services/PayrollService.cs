using PayrollManagement.DTOs;
using PayrollManagement.Repositories;

namespace PayrollManagement.Services
{
    public class PayrollService:IPayrollService
    {
        private readonly IPayrollRepository _repository;

        public PayrollService(
            IPayrollRepository repository)
        {
            _repository = repository;
        }

        public async Task RunPayrollAsync(
            int month,
            int year)
        {
            await _repository.RunPayrollAsync(
                month,
                year);
        }

        public async Task<IEnumerable<PayrollResult>>
            GetPayrollAsync(
                int month,
                int year)
        {
            return await _repository
                .GetPayrollAsync(month, year);
        }

        public async Task<PayrollResult>
            GetPayslipAsync(
                int runId,
                int employeeId)
        {
            return await _repository
                .GetPayslipAsync(
                    runId,
                    employeeId);
        }
    }
}
