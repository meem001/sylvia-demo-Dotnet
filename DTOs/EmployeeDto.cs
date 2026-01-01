namespace Demo.DTOs
{
    public class EmployeeDto
    {
        public long Id { get; set; }
        public string EmployeeCode { get; set; } = "";
        public string FullName { get; set; } = "";

        public long GradeId { get; set; }
        public string GradeName { get; set; } = "";

        public long DepartmentId { get; set; }
        public string DepartmentName { get; set; } = "";

        public long DesignationId { get; set; }
        public string DesignationName { get; set; } = "";

        public decimal BasicSalary { get; set; }
        public int Status { get; set; }
    }
}
