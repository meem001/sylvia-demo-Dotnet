using System.ComponentModel.DataAnnotations;
using Demo.Enums;

namespace Demo.Models
{
    
    public class PayrollHead
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        public PayrollHeadType HeadType { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
