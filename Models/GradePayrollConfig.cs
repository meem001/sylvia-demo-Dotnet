using System.ComponentModel.DataAnnotations;
using Demo.Enums;

namespace Demo.Models
{
    
    public class GradePayrollConfig
    {
        [Key]
        public long Id { get; set; }

        public long GradeId { get; set; }
        public Grade Grade { get; set; }

        public long PayrollHeadId { get; set; }
        public PayrollHead PayrollHead { get; set; }

        public PayrollValueType ValueType { get; set; }

        public decimal Value { get; set; }

        

        public bool IsActive { get; set; } = true;

    }
}
