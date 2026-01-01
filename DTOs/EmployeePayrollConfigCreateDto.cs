namespace Demo.DTOs
{
    public class EmployeePayrollConfigCreateDto
    {
        public long EmployeeId { get; set; }
        public long PayrollHeadId { get; set; }
        public int ValueType { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
    }
}
