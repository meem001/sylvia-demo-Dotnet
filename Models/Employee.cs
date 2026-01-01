using Demo.Enums;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Demo.Models
{
    public class Employee
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public string EmployeeCode { get; set; }

        [Required]
        public string FullName { get; set; }

        public long GradeId { get; set; }
        public Grade Grade { get; set; }

        public long DepartmentId { get; set; }
        public Department Department { get; set; }

        public long DesignationId { get; set; }
        public Designation Designation { get; set; }

        public decimal BasicSalary { get; set; }

        public EmployeeStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
