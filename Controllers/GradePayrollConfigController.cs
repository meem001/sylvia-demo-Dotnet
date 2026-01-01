using Demo.Data;
using Demo.DTOs;
using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/grade-payroll-configs")]
    public class GradePayrollConfigController : ControllerBase
    {
        private readonly HrisDbContext _context;

        public GradePayrollConfigController(HrisDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.GradePayrollConfigs
                .Include(x => x.Grade)
                .Include(x => x.PayrollHead)
                .Select(x => new GradePayrollConfigDto
                {
                    Id = x.Id,
                    GradeId = x.GradeId,
                    GradeName = x.Grade.Name,
                    PayrollHeadId = x.PayrollHeadId,
                    PayrollHeadName = x.PayrollHead.Name,
                    ValueType = (int)x.ValueType,
                    Value = x.Value,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(GradePayrollConfigCreateDto dto)
        {
            if (dto.Value < 0)
                return BadRequest("Value cannot be negative");

            var config = new GradePayrollConfig
            {
                GradeId = dto.GradeId,
                PayrollHeadId = dto.PayrollHeadId,
                ValueType = (Demo.Enums.PayrollValueType)dto.ValueType,
                Value = dto.Value,
                IsActive = dto.IsActive
            };

            _context.GradePayrollConfigs.Add(config);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
