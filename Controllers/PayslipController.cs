using Demo.DTOs;
using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/payslips")]
    public class PayslipController : ControllerBase
    {
        private readonly IRepository<PayrollResult> _payrollResultRepo;
        private readonly IRepository<PayrollResultItem> _itemRepo;
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<PayrollHead> _payrollHeadRepo;

        public PayslipController(
            IRepository<PayrollResult> payrollResultRepo,
            IRepository<PayrollResultItem> itemRepo,
            IRepository<Employee> employeeRepo,
            IRepository<PayrollHead> payrollHeadRepo)
        {
            _payrollResultRepo = payrollResultRepo;
            _itemRepo = itemRepo;
            _employeeRepo = employeeRepo;
            _payrollHeadRepo = payrollHeadRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetPayslip(
            [FromQuery] long employeeId,
            [FromQuery] int month,
            [FromQuery] int year)
        {
            var payroll = (await _payrollResultRepo.GetAllAsync())
                .FirstOrDefault(x =>
                    x.EmployeeId == employeeId &&
                    x.Month == month &&
                    x.Year == year);

            if (payroll == null)
                return NotFound("Payslip not found");

            var employee = await _employeeRepo.GetByIdAsync(employeeId);

            var items = (await _itemRepo.GetAllAsync())
                .Where(x => x.PayrollResultId == payroll.Id)
                .ToList();

            var resultItems = new List<PayrollResultItemDto>();

            foreach (var item in items)
            {
                var head = await _payrollHeadRepo.GetByIdAsync(item.PayrollHeadId);

                resultItems.Add(new PayrollResultItemDto
                {
                    PayrollHeadName = head?.Name ?? "",
                    Amount = item.Amount
                });
            }

            return Ok(new PayrollResultDto
            {
                EmployeeId = employeeId,
                EmployeeName = employee?.FullName ?? "",
                Month = month,
                Year = year,
                GrossSalary = payroll.GrossSalary,
                TotalDeductions = payroll.TotalDeductions,
                NetSalary = payroll.NetSalary,
                Items = resultItems
            });
        }
    }
}

