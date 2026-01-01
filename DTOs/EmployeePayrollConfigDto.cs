namespace Demo.DTOs
{
    public class EmployeePayrollConfigDto
    {
        public long Id { get; set; }

        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";

        public long PayrollHeadId { get; set; }
        public string PayrollHeadName { get; set; } = "";

        public int ValueType { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
    }
}
