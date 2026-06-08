using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PayrollManagement.DTOs;
using PayrollManagement.Services;

namespace PayrollManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _service;

        public PayrollController(
            IPayrollService service)
        {
            _service = service;
        }

        [HttpPost("run")]
        public async Task<IActionResult>
            RunPayroll(
            PayrollRunRequest request)
        {
            await _service.RunPayrollAsync(
                request.Month,
                request.Year);

            return Created("", new
            {
                Message = "Payroll Run Completed"
            });
        }

        [HttpGet("{month}/{year}")]
        public async Task<IActionResult>
            GetPayroll(
            int month,
            int year)
        {
            var result =
                await _service.GetPayrollAsync(
                    month,
                    year);

            return Ok(result);
        }

        [HttpGet("{runId}/slip/{employeeId}")]
        public async Task<IActionResult>
            GetPayslip(
            int runId,
            int employeeId)
        {
            var result =
                await _service.GetPayslipAsync(
                    runId,
                    employeeId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
