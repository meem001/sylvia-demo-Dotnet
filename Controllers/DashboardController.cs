using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IRepository<Employee> _employeeRepo;

        public DashboardController(IRepository<Employee> employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var employees = await _employeeRepo.GetAllAsync();

            var total = employees.Count;
            var active = employees.Count(e => e.Status == Enums.EmployeeStatus.Active);
            var inactive = employees.Count(e => e.Status == Enums.EmployeeStatus.Inactive);

            return Ok(new
            {
                totalEmployees = total,
                activeEmployees = active,
                inactiveEmployees = inactive
            });
        }
    }
}

