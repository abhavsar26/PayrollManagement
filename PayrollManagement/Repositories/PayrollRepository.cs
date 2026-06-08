using Dapper;
using Microsoft.Data.SqlClient;
using PayrollManagement.DTOs;
using System;
using System.Data;

namespace PayrollManagement.Repositories
{
    public class PayrollRepository:IPayrollRepository
    {
        private readonly IConfiguration _configuration;

        public PayrollRepository(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task RunPayrollAsync(
            int month,
            int year)
        {
            using var connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            await connection.ExecuteAsync(
                "usp_RunPayroll",
                new
                {
                    Month = month,
                    Year = year
                },
                commandType:
                CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<PayrollResult>>
            GetPayrollAsync(
                int month,
                int year)
        {
            using var connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string sql =
            @"SELECT
                e.EmployeeId,
                e.EmployeeName,
                e.BasicSalary,
                pd.WorkingDays,
                pd.DaysPresent,
                pd.GrossPay,
                pd.PFDeduction,
                pd.ProfessionalTax,
                pd.NetPay
              FROM PayrollDetails pd
              INNER JOIN Employees e
              ON e.EmployeeId = pd.EmployeeId
              INNER JOIN PayrollRuns pr
              ON pr.PayrollRunId = pd.PayrollRunId
             
            WHERE pr.PayrollMonth = @Month
AND pr.PayrollYear = @Year";

            return await connection.QueryAsync<PayrollResult>(
                sql,
                new
                {
                    Month = month,
                    Year = year
                });
        }

        public async Task<PayrollResult>
            GetPayslipAsync(
                int runId,
                int employeeId)
        {
            using var connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string sql =
            @"SELECT TOP 1
                e.EmployeeId,
                e.EmployeeName,
                e.BasicSalary,
                pd.WorkingDays,
                pd.DaysPresent,
                pd.GrossPay,
                pd.PFDeduction,
                pd.ProfessionalTax,
                pd.NetPay
              FROM PayrollDetails pd
              INNER JOIN Employees e
              ON e.EmployeeId = pd.EmployeeId
              WHERE pd.PayrollRunId=@RunId
              AND pd.EmployeeId=@EmployeeId";

            return await connection.QueryFirstOrDefaultAsync<PayrollResult>(
                sql,
                new
                {
                    RunId = runId,
                    EmployeeId = employeeId
                });
        }
    }
}
