public class PayrollSummaryDto
{

    public long EmployeeId { get; set; }
    public string EmployeeCode { get; set; }
    public string EmployeeName { get; set; }
    public string GradeName { get; set; }
    public decimal BasicSalary { get; set; }

    // 🔥 Dynamic allowance columns
    public Dictionary<string, decimal> AllowanceMap { get; set; }

    public decimal TotalAllowance { get; set; }
    public decimal TotalDeduction { get; set; }
    public decimal NetSalary { get; set; }
}

