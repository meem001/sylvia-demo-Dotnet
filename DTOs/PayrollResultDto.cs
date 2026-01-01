namespace Demo.DTOs
{
    public class PayrollResultDto
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal GrossSalary { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }

        public List<PayrollResultItemDto> Items { get; set; } = new();
    }
}
