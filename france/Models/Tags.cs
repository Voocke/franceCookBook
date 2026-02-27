using System.ComponentModel.DataAnnotations;

namespace france.Models
{
    public class Tags
    {
        [Key]
        public int TagId { get; set; }

        [Required]
        [StringLength(50)]
        public string? TagName { get; set; }
    }
}
