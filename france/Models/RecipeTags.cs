using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace france.Models
{
    public class RecipeTags
    {
        [Key]
        public int RecipeTagId { get; set; }
        public int RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipes? Recipes { get; set; }

        public int TagId { get; set; }
        [ForeignKey("TagId")]
        public Tags? Tags { get; set; }

    }
}
