using Demo.DTOs;
using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/designations")]
    public class DesignationController : ControllerBase
    {
        private readonly IRepository<Designation> _repo;

        public DesignationController(IRepository<Designation> repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list.Select(d => new DesignationDto
            {
                Id = d.Id,
                Name = d.Name
            }));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateNameDto dto)
        {
            var designation = new Designation
            {
                Name = dto.Name
            };

            await _repo.AddAsync(designation);
            await _repo.SaveAsync();

            return Ok();
        }
    }
}
