using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace france.Models
{
    public class Recipes
    {
        [Key]
        public int RecipeId { get; set; }
        [Required(ErrorMessage = "Введите название блюда")]
        [StringLength(50, ErrorMessage = "Название блюда не должно превышать 50 символов")]
        public string? RecipeName { get; set; }
        [Required(ErrorMessage = "Введите описание блюда")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Categories? Category { get; set; }

        public int AuthorId { get; set; }
        [ForeignKey("AuthorId")]
        public Authors? Author { get; set; }

        [Range(1, 14400, ErrorMessage = "Время приготовления должно быть больше 0")]
        public int CookingTime { get; set; } //in minutes

        [StringLength(50)]
        public string? Image { get; set; }

    }
}
