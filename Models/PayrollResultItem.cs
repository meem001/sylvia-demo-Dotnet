using System.ComponentModel.DataAnnotations;

namespace Demo.Models
{
    public class PayrollResultItem
    {
        [Key]
        public long Id { get; set; }

        public long PayrollResultId { get; set; }
        public PayrollResult PayrollResult { get; set; }

        public long PayrollHeadId { get; set; }
        public PayrollHead PayrollHead { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
