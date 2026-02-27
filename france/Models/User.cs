using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace france.Models
{
    public class User
    {
        [Key]
        public int IdUser { get; set; }

        // Отображаемое имя пользователя (например, ФИО или ник)
        [Required]
        [StringLength(50)]
        public string? Name { get; set; }

        [Range (0, 120)]
        public int Age { get; set; }

        // Логин, по которому пользователь будет входить в систему
        [Required]
        [StringLength(50)]
        public string? Login { get; set; }

        // Пароль, для учебных целей храним как обычную строку.
        // В реальных проектах на этом месте должен быть хеш пароля.
        [Required]
        [StringLength(100)]
        public string? Password { get; set; }

        public int IdRole { get; set; }
        [ForeignKey("IdRole")]
        public Role? Role { get; set; }
    }
}
