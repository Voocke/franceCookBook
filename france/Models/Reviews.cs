using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace france.Models
{
    public class Reviews
    {
        [Key]
        public int ReviewId { get; set; }
        public int RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipes? Recipes { get; set; }
        [Required]
        [StringLength(500)]
        public string? ReviewText { get; set; }
        public int ? Rating { get; set; }

    }
}
