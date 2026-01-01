using Demo.DTOs;
using Demo.Enums;
using Demo.Models;
using Demo.Repositories;

namespace Demo.Services
{
    public class EmployeeService
    {
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<PayrollResult> _payrollResultRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IRepository<Designation> _designationRepo;
        private readonly IRepository<Grade> _gradeRepo;

        public EmployeeService(
            IRepository<Employee> employeeRepo,
            IRepository<PayrollResult> payrollResultRepo,
            IRepository<Department> departmentRepo,
            IRepository<Designation> designationRepo,
            IRepository<Grade> gradeRepo)
        {
            _employeeRepo = employeeRepo;
            _payrollResultRepo = payrollResultRepo;
            _departmentRepo = departmentRepo;
            _designationRepo = designationRepo;
            _gradeRepo = gradeRepo;
        }

        // GET ALL
        public async Task<List<EmployeeDto>> GetAll()
        {
            var employees = await _employeeRepo.GetAllAsync();

            var result = new List<EmployeeDto>();

            foreach (var e in employees)
            {
                var department = await _departmentRepo.GetByIdAsync(e.DepartmentId);
                var designation = await _designationRepo.GetByIdAsync(e.DesignationId);
                var grade = await _gradeRepo.GetByIdAsync(e.GradeId);

                result.Add(new EmployeeDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    BasicSalary = e.BasicSalary,
                    Status = (int)e.Status,

                    DepartmentId = e.DepartmentId,
                    DepartmentName = department?.Name ?? "",

                    DesignationId = e.DesignationId,
                    DesignationName = designation?.Name ?? "",

                    GradeId = e.GradeId,
                    GradeName = grade?.Name ?? ""
                });
            }

            return result;
        }

        // GET BY ID
        public async Task<EmployeeDto?> GetById(long id)
        {
            var e = await _employeeRepo.GetByIdAsync(id);
            if (e == null) return null;

            var department = await _departmentRepo.GetByIdAsync(e.DepartmentId);
            var designation = await _designationRepo.GetByIdAsync(e.DesignationId);
            var grade = await _gradeRepo.GetByIdAsync(e.GradeId);

            return new EmployeeDto
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                BasicSalary = e.BasicSalary,
                Status = (int)e.Status,

                DepartmentId = e.DepartmentId,
                DepartmentName = department?.Name ?? "",

                DesignationId = e.DesignationId,
                DesignationName = designation?.Name ?? "",

                GradeId = e.GradeId,
                GradeName = grade?.Name ?? ""
            };
        }

        // CREATE
        public async Task Create(EmployeeCreateDto dto)
        {
            if (dto.BasicSalary < 0)
                throw new Exception("Basic salary can't be negative");

            var employee = new Employee
            {
                EmployeeCode = dto.EmployeeCode,
                FullName = dto.FullName,
                GradeId = dto.GradeId,
                DepartmentId = dto.DepartmentId,
                DesignationId = dto.DesignationId,
                BasicSalary = dto.BasicSalary,
                Status = (Demo.Enums.EmployeeStatus)dto.Status
            };

            await _employeeRepo.AddAsync(employee);
            await _employeeRepo.SaveAsync();
        }

        // UPDATE
        public async Task Update(long id, EmployeeUpdateDto dto)
        {
            var employee = await _employeeRepo.GetByIdAsync(id);
            if (employee == null)
                throw new Exception("Can't find any Employee");

            employee.FullName = dto.FullName;
            employee.GradeId = dto.GradeId;
            employee.DepartmentId = dto.DepartmentId;
            employee.DesignationId = dto.DesignationId;
            employee.BasicSalary = dto.BasicSalary;
            employee.Status = (Demo.Enums.EmployeeStatus)dto.Status;

            _employeeRepo.Update(employee);
            await _employeeRepo.SaveAsync();
        }

        //DEACTIVE

        public async Task Deactivate(long id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id);
            if (employee == null)
                throw new Exception("Employee not found");

            employee.Status = EmployeeStatus.Inactive;

            _employeeRepo.Update(employee);
            await _employeeRepo.SaveAsync();
        }


        // DELETE
        public async Task Delete(long id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id);
            if (employee == null)
                throw new Exception("Employee not found");

            // 🔒 Payroll check
            var payrolls = await _payrollResultRepo.GetAllAsync();
            if (payrolls.Any(p => p.EmployeeId == id))
                throw new Exception("This Employee has Payroll, that's why this can't to deleted");

            _employeeRepo.Delete(employee);
            await _employeeRepo.SaveAsync();
        }
    }
}
