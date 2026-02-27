using System.ComponentModel.DataAnnotations;

namespace france.Models
{
    public class Ingredients
    {
        [Key]
        public int IngredientId { get; set; }
        [Required]
        public string? IngredientName { get; set; }
    }
}
