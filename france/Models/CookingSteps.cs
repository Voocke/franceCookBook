using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace france.Models
{
    public class CookingSteps
    {
        [Key]
        public int StepId { get; set; }
       
        public int IdRecipe { get; set; }
        [ForeignKey("RecipeId")]
        public Recipes? Recipe { get; set; }
        public int StepNumber { get; set; }
        public string? StepDescription { get; set; } 
    }
}
