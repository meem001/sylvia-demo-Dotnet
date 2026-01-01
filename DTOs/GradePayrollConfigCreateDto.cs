namespace Demo.DTOs
{
    public class GradePayrollConfigCreateDto
    {
        public long GradeId { get; set; }
        public long PayrollHeadId { get; set; }
        public int ValueType { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
       
    }
}
