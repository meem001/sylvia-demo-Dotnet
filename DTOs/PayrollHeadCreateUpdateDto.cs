namespace Demo.DTOs
{
    public class PayrollHeadCreateUpdateDto
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public int HeadType { get; set; }
        public bool IsActive { get; set; }
    }
}
