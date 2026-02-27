using System.ComponentModel.DataAnnotations;

namespace france.Models
{
    public class Authors
    {
        [Key]
        public int AuthorId { get; set; }
        [Required]
        [StringLength(50)]
        public string? AuthorName { get; set; }

        [Required]
        [StringLength(50)]
        public string? Login { get; set; }
        [Required]
        [StringLength(50)]
        public string? Password { get; set; }

        [Required]
        [StringLength(50)]
        public string? Role { get; set; }

    }
}
