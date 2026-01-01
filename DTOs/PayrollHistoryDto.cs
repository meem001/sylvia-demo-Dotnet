namespace Demo.DTOs
{
    public class PayrollHistoryDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public int EmployeeCount { get; set; }
        public decimal TotalGross { get; set; }
        public decimal TotalDeduction { get; set; }
        public decimal TotalNet { get; set; }
    }
}
