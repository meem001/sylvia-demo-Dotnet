using Demo.DTOs;
using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/departments")]
    public class DepartmentController : ControllerBase
    {
        private readonly IRepository<Department> _repo;

        public DepartmentController(IRepository<Department> repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list.Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name
            }));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateNameDto dto)
        {
            var department = new Department
            {
                Name = dto.Name
            };

            await _repo.AddAsync(department);
            await _repo.SaveAsync();

            return Ok();
        }
    }
}
