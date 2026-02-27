using System.ComponentModel.DataAnnotations;

namespace france.ViewModels
{
    public class LoginViewModel
    {
        // Логин, который пользователь вводит на форме входа.
        [Display(Name = "Логин")]
        [Required(ErrorMessage = "Введите логин")]
        [StringLength(50)]
        public string? Login { get; set; }

        // Пароль, который пользователь вводит на форме входа.
        [Display(Name = "Пароль")]
        [Required(ErrorMessage = "Введите пароль")]
        [StringLength(50, ErrorMessage = "Пароль не должен превышать 50 символов")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
    }
}

