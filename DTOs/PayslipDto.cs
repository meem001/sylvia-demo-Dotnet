namespace Demo.DTOs
{
    public class PayslipDto
    {

        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Grade { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal BasicSalary { get; set; }
        public decimal TotalAllowances { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }

        public List<PayslipItemDto> Items { get; set; }
    }
}
