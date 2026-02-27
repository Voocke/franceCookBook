using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace france.Models
{
    public class RecipeIngredients
    {
        [Key]
        public int RecipeIngredientsId { get; set; }
        public int RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipes? Recipes { get; set; }

        public int IngredientId { get; set; }
        [ForeignKey("IngreientId")]
        public Ingredients? Ingredients { get; set; }
        [Required]
        [StringLength(25)]
        public string? Quantity { get; set; }
    }
}
