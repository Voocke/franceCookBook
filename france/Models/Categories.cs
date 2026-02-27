using System.ComponentModel.DataAnnotations;

namespace france.Models
{
    public class Categories
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        [StringLength(50)]
        public string? CategoryName { get; set; }

    }
}
