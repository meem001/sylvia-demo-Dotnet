using Demo.DTOs;
using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/payroll-heads")]
    public class PayrollHeadController : ControllerBase
    {
        private readonly IRepository<PayrollHead> _repo;

        public PayrollHeadController(IRepository<PayrollHead> repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();

            return Ok(list.Select(p => new PayrollHeadDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                HeadType = (int)p.HeadType,
                IsActive = p.IsActive
            }));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return NotFound();

            return Ok(new PayrollHeadDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                HeadType = (int)p.HeadType,
                IsActive = p.IsActive
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, PayrollHeadCreateUpdateDto dto)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return NotFound();

            p.Code = dto.Code;
            p.Name = dto.Name;
            p.HeadType = (Demo.Enums.PayrollHeadType)dto.HeadType;
            p.IsActive = dto.IsActive;

            _repo.Update(p);
            await _repo.SaveAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return NotFound();

            _repo.Delete(p);
            await _repo.SaveAsync();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PayrollHeadCreateUpdateDto dto)
        {
            var payrollHead = new PayrollHead
            {
                Code = dto.Code,
                Name = dto.Name,
                HeadType = (Demo.Enums.PayrollHeadType)dto.HeadType,
                IsActive = dto.IsActive
            };

            await _repo.AddAsync(payrollHead);
            await _repo.SaveAsync();

            return Ok();
        }
    }
}
