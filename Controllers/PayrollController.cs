using Demo.DTOs;
using Demo.Enums;
using Demo.Models;
using Demo.Repositories;
using Demo.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/payroll")]
    public class PayrollController : ControllerBase
    {
        private readonly PayrollProcessingService _payrollService;
        private readonly IRepository<PayrollResult> _payrollResultRepo;
        private readonly IRepository<PayrollResultItem> _payrollResultItemRepo;
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<Grade> _gradeRepo;
        private readonly IRepository<PayrollHead> _payrollHeadRepo;

        public PayrollController(
            PayrollProcessingService payrollService,
            IRepository<PayrollResult> payrollResultRepo,
            IRepository<PayrollResultItem> payrollResultItemRepo,
            IRepository<Employee> employeeRepo,
            IRepository<Grade> gradeRepo,
            IRepository<PayrollHead> payrollHeadRepo
        )
        {
            _payrollService = payrollService;
            _payrollResultRepo = payrollResultRepo;
            _payrollResultItemRepo = payrollResultItemRepo;
            _employeeRepo = employeeRepo;
            _gradeRepo = gradeRepo;
            _payrollHeadRepo = payrollHeadRepo;
        }

        // ================= PAYROLL PROCESS =================
        [HttpPost("process")]
        public async Task<IActionResult> Process([FromBody] PayrollProcessRequestDto dto)
        {
            var result = await _payrollService.ProcessPayroll(dto);
            return Ok(result);
        }

        // ================= PAYSLIP =================
        [HttpGet("payslip/{employeeId}/{month}/{year}")]
        public async Task<IActionResult> GetPayslip(long employeeId, int month, int year)
        {
            var result = await _payrollService.GetPayslip(employeeId, month, year);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // ================= MONTHLY PAYROLL RESULTS =================
        [HttpGet("results")]
        public async Task<IActionResult> GetResults(
            [FromQuery] int month,
            [FromQuery] int year)
        {
            var payrolls = (await _payrollResultRepo.GetAllAsync())
                .Where(p => p.Month == month && p.Year == year)
                .ToList();

            if (!payrolls.Any())
                return Ok(new List<PayrollSummaryDto>());

            var employees = (await _employeeRepo.GetAllAsync())
                .ToDictionary(e => e.Id);

            var grades = (await _gradeRepo.GetAllAsync())
                .ToDictionary(g => g.Id);

            var items = await _payrollResultItemRepo.GetAllAsync();
            var heads = await _payrollHeadRepo.GetAllAsync();

            var allowanceHeads = heads
                .Where(h => h.HeadType == PayrollHeadType.Allowance)
                .ToList();

            var deductionHeadIds = heads
                .Where(h => h.HeadType == PayrollHeadType.Deduction)
                .Select(h => h.Id)
                .ToHashSet();

            var result = payrolls.Select(p =>
            {
                var emp = employees[p.EmployeeId];
                var grade = grades[emp.GradeId];

                var empItems = items
                    .Where(i => i.PayrollResultId == p.Id)
                    .ToList();

                var allowanceMap = allowanceHeads.ToDictionary(
                    h => h.Name,
                    h => empItems
                            .Where(i => i.PayrollHeadId == h.Id)
                            .Sum(i => i.Amount)
                );

                var totalDeduction = empItems
                    .Where(i => deductionHeadIds.Contains(i.PayrollHeadId))
                    .Sum(i => i.Amount);

                return new PayrollSummaryDto
                {
                    EmployeeId = emp.Id,
                    EmployeeCode = emp.EmployeeCode,
                    EmployeeName = emp.FullName,
                    GradeName = grade.Name,
                    BasicSalary = emp.BasicSalary,

                    AllowanceMap = allowanceMap,
                    TotalAllowance = allowanceMap.Values.Sum(),

                    TotalDeduction = totalDeduction,
                    NetSalary = p.NetSalary
                };
            }).ToList();

            return Ok(result);
        }

        // ================= PAYROLL HISTORY =================
        [HttpGet("history")]
        public async Task<IActionResult> GetPayrollHistory()
        {
            var payrolls = await _payrollResultRepo.GetAllAsync();

            if (!payrolls.Any())
                return Ok(new List<PayrollHistoryDto>());

            var history = payrolls
                .GroupBy(p => new { p.Month, p.Year })
                .Select(g => new PayrollHistoryDto
                {
                    Month = g.Key.Month,
                    Year = g.Key.Year,
                    EmployeeCount = g.Count(),
                    TotalGross = g.Sum(x => x.GrossSalary),
                    TotalDeduction = g.Sum(x => x.TotalDeductions),
                    TotalNet = g.Sum(x => x.NetSalary)
                })
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToList();

            return Ok(history);
        }
    }
}
