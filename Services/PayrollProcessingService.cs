using Demo.Data;
using Demo.DTOs;
using Demo.Enums;
using Demo.Models;
using Demo.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Demo.Services
{
    public class PayrollProcessingService
    {
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<PayrollHead> _payrollHeadRepo;
        private readonly IRepository<EmployeePayrollConfig> _employeeConfigRepo;
        private readonly IRepository<GradePayrollConfig> _gradeConfigRepo;
        private readonly IRepository<PayrollResult> _payrollResultRepo;
        private readonly IRepository<PayrollResultItem> _payrollResultItemRepo;
        private readonly HrisDbContext _context;

        public PayrollProcessingService(
            IRepository<Employee> employeeRepo,
            IRepository<PayrollHead> payrollHeadRepo,
            IRepository<EmployeePayrollConfig> employeeConfigRepo,
            IRepository<GradePayrollConfig> gradeConfigRepo,
            IRepository<PayrollResult> payrollResultRepo,
            IRepository<PayrollResultItem> payrollResultItemRepo,
            HrisDbContext context)
        {
            _employeeRepo = employeeRepo;
            _payrollHeadRepo = payrollHeadRepo;
            _employeeConfigRepo = employeeConfigRepo;
            _gradeConfigRepo = gradeConfigRepo;
            _payrollResultRepo = payrollResultRepo;
            _payrollResultItemRepo = payrollResultItemRepo;
            _context = context;
        }

        // ================= PAYROLL PROCESS (MODIFIED) =================
        public async Task<PayrollProcessResponseDto> ProcessPayroll(PayrollProcessRequestDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingPayrolls = await _payrollResultRepo.GetAllAsync();

                if (existingPayrolls.Any(x => x.Month == dto.Month && x.Year == dto.Year))
                {
                    return new PayrollProcessResponseDto
                    {
                        AlreadyProcessed = true,
                        Message = "This month's payroll has already been processed."
                    };
                }

                var employees = (await _employeeRepo.GetAllAsync())
                    .Where(e => e.Status == EmployeeStatus.Active)
                    .ToList();

                var payrollHeads = (await _payrollHeadRepo.GetAllAsync())
                    .Where(h => h.IsActive)
                    .ToList();

                var employeeConfigs = (await _employeeConfigRepo.GetAllAsync())
                    .Where(x => x.IsActive)
                    .ToList();

                var gradeConfigs = (await _gradeConfigRepo.GetAllAsync())
                    .Where(x => x.IsActive)
                    .ToList();

                foreach (var emp in employees)
                {
                    decimal gross = emp.BasicSalary;
                    decimal totalDeduction = 0;

                    var payrollResult = new PayrollResult
                    {
                        EmployeeId = emp.Id,
                        Month = dto.Month,
                        Year = dto.Year
                    };

                    await _payrollResultRepo.AddAsync(payrollResult);
                    await _payrollResultRepo.SaveAsync();

                    foreach (var head in payrollHeads)
                    {
                        decimal amount = 0;

                        var empConfig = employeeConfigs.FirstOrDefault(x =>
                            x.EmployeeId == emp.Id &&
                            x.PayrollHeadId == head.Id);

                        var gradeConfig = gradeConfigs.FirstOrDefault(x =>
                            x.GradeId == emp.GradeId &&
                            x.PayrollHeadId == head.Id);

                        PayrollValueType valueType;
                        decimal value;

                        if (empConfig != null)
                        {
                            valueType = empConfig.ValueType;
                            value = empConfig.Value;
                        }
                        else if (gradeConfig != null)
                        {
                            valueType = gradeConfig.ValueType;
                            value = gradeConfig.Value;
                        }
                        else
                        {
                            continue;
                        }

                        if (valueType == PayrollValueType.PercentageOfBasic)
                            amount = emp.BasicSalary * value / 100;
                        else
                            amount = value;

                        if (head.HeadType == PayrollHeadType.Allowance)
                            gross += amount;
                        else
                            totalDeduction += amount;

                        await _payrollResultItemRepo.AddAsync(new PayrollResultItem
                        {
                            PayrollResultId = payrollResult.Id,
                            PayrollHeadId = head.Id,
                            Amount = amount
                        });
                    }

                    payrollResult.GrossSalary = gross;
                    payrollResult.TotalDeductions = totalDeduction;
                    payrollResult.NetSalary = gross - totalDeduction;

                    _payrollResultRepo.Update(payrollResult);
                    await _payrollResultRepo.SaveAsync();
                }

                await transaction.CommitAsync();

                return new PayrollProcessResponseDto
                {
                    AlreadyProcessed = false,
                    Message = "Payroll processed successfully."
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ================= PAYSLIP (UNCHANGED) =================
        public async Task<PayslipDto?> GetPayslip(long employeeId, int month, int year)
        {
            var payrollResult = await _context.PayrollResults
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.Month == month &&
                    x.Year == year);

            if (payrollResult == null)
                return null;

            var employee = await _context.Employees
                .Include(x => x.Grade)
                .Include(x => x.Department)
                .Include(x => x.Designation)
                .FirstAsync(x => x.Id == employeeId);

            var items = await _context.PayrollResultItems
                .Where(x => x.PayrollResultId == payrollResult.Id)
                .Include(x => x.PayrollHead)
                .ToListAsync();

            return new PayslipDto
            {
                EmployeeCode = employee.EmployeeCode,
                EmployeeName = employee.FullName,
                Grade = employee.Grade.Name,
                Department = employee.Department.Name,
                Designation = employee.Designation.Name,

                Month = month,
                Year = year,

                BasicSalary = employee.BasicSalary,
                TotalAllowances = payrollResult.GrossSalary - employee.BasicSalary,
                TotalDeductions = payrollResult.TotalDeductions,
                NetSalary = payrollResult.NetSalary,

                Items = items.Select(i => new PayslipItemDto
                {
                    PayrollHeadName = i.PayrollHead.Name,
                    HeadType = i.PayrollHead.HeadType.ToString(),
                    Amount = i.Amount
                }).ToList()
            };
        }
    }
}
