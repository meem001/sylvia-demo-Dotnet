using Demo.Data;
using Demo.DTOs;
using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/employee-payroll-configs")]
    public class EmployeePayrollConfigController : ControllerBase
    {
        private readonly IRepository<EmployeePayrollConfig> _repo;
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<PayrollHead> _payrollHeadRepo;
        private readonly HrisDbContext _context;

        public EmployeePayrollConfigController(
            IRepository<EmployeePayrollConfig> repo,
            IRepository<Employee> employeeRepo,
            IRepository<PayrollHead> payrollHeadRepo,
            HrisDbContext context)
        {
            _repo = repo;
            _employeeRepo = employeeRepo;
            _payrollHeadRepo = payrollHeadRepo;
            _context = context;
        }

        // ✅ GET: Employee overrides with names
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.EmployeePayrollConfigs
                .Include(x => x.Employee)
                .Include(x => x.PayrollHead)
                .Select(x => new
                {
                    x.Id,
                    x.EmployeeId,
                    EmployeeCode = x.Employee.EmployeeCode,
                    EmployeeName = x.Employee.FullName,
                    x.PayrollHeadId,
                    PayrollHeadName = x.PayrollHead.Name,
                    ValueType = (int)x.ValueType,
                    x.Value,
                    x.IsActive
                })
                .ToListAsync();

            return Ok(list);
        }


        // ✅ DELETE: remove employee override
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var config = await _repo.GetByIdAsync(id);
            if (config == null)
                return NotFound("Override not found");

            _repo.Delete(config);
            await _repo.SaveAsync();

            return Ok();
        }

        // ✅ POST: create override
        [HttpPost]
        public async Task<IActionResult> Create(EmployeePayrollConfigCreateDto dto)
        {
            if (dto.Value < 0)
                return BadRequest("Value cannot be negative");

            var employee = await _employeeRepo.GetByIdAsync(dto.EmployeeId);
            if (employee == null)
                return BadRequest("Invalid EmployeeId");

            var head = await _payrollHeadRepo.GetByIdAsync(dto.PayrollHeadId);
            if (head == null)
                return BadRequest("Invalid PayrollHeadId");

            var config = new EmployeePayrollConfig
            {
                EmployeeId = dto.EmployeeId,
                PayrollHeadId = dto.PayrollHeadId,
                ValueType = (Demo.Enums.PayrollValueType)dto.ValueType,
                Value = dto.Value,
                IsActive = dto.IsActive
            };

            await _repo.AddAsync(config);
            await _repo.SaveAsync();

            return Ok();
        }
    }
}
