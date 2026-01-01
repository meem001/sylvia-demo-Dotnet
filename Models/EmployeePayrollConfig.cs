using Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace Demo.Models
{
    public class EmployeePayrollConfig
    {
        [Key]
        public long Id { get; set; }

        public long EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public long PayrollHeadId { get; set; }
        public PayrollHead PayrollHead { get; set; }

        public PayrollValueType ValueType { get; set; }

        public decimal Value { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
