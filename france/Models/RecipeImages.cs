using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace france.Models
{
    public class RecipeImages
    {
        [Key]
        public int ImageId { get; set; }
        public int RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipes? Recipes { get; set; }
        [Required]
        [StringLength(50)]
        public string? ImagePath { get; set; }
    }
}
