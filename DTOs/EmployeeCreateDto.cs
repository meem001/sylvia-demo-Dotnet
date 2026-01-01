namespace Demo.DTOs
{
    public class EmployeeCreateDto
    {
        public string EmployeeCode { get; set; } = "";
        public string FullName { get; set; } = "";

        public long GradeId { get; set; }
        public long DepartmentId { get; set; }
        public long DesignationId { get; set; }

        public decimal BasicSalary { get; set; }
        public int Status { get; set; }
    }
}
