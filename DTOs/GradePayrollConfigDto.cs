namespace Demo.DTOs
{
    public class GradePayrollConfigDto
    {
        public long Id { get; set; }

        public long GradeId { get; set; }
        public string GradeName { get; set; } = string.Empty;

        public long PayrollHeadId { get; set; }
        public string PayrollHeadName { get; set; } = string.Empty;

        public int ValueType { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
    }
}
