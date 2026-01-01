namespace Demo.DTOs
{
    public class EmployeeAllowanceSummaryDto
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public List<EmployeeAllowanceItemDto> Allowances { get; set; }
        public decimal TotalAllowance { get; set; }
    }
}

