namespace Demo.DTOs
{
    public class PayrollHeadDto
    {
        public long Id { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public int HeadType { get; set; }
        public bool IsActive { get; set; }
    }
}
