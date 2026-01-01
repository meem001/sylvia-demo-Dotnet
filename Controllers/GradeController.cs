using Demo.DTOs;
using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/grades")]
    public class GradeController : ControllerBase
    {
        private readonly IRepository<Grade> _repo;

        public GradeController(IRepository<Grade> repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list.Select(g => new GradeDto
            {
                Id = g.Id,
                Name = g.Name
            }));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateNameDto dto)
        {
            var grade = new Grade
            {
                Name = dto.Name
            };

            await _repo.AddAsync(grade);
            await _repo.SaveAsync();

            return Ok();
        }
    }
}