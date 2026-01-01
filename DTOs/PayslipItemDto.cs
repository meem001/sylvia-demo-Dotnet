namespace Demo.DTOs
{
    public class PayslipItemDto
    {
        public string PayrollHeadName { get; set; }
        public string HeadType { get; set; } // Allowance / Deduction
        public decimal Amount { get; set; }
    }
}
