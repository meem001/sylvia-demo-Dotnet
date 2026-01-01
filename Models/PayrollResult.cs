using System.ComponentModel.DataAnnotations;

namespace Demo.Models
{
    public class PayrollResult
    {
        [Key]
        public long Id { get; set; }

        public long EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal GrossSalary { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
