using System.ComponentModel.DataAnnotations;

namespace Demo.Models
{
    public class Designation
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
