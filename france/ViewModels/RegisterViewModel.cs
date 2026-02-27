using System.ComponentModel.DataAnnotations;

namespace france.ViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "Имя")]
        [Required(ErrorMessage = "Введите имя")]
        [StringLength(50)]
        public string? Name { get; set; }

        [Display(Name = "Возраст")]
        [Range(12, 120, ErrorMessage = "Возраст должен быть от 12 до 120")]
        public int Age { get; set; }

        [Display(Name = "Логин")]
        [Required(ErrorMessage = "Введите логин")]
        [StringLength(50)]
        public string? Login { get; set; }

        [Display(Name = "Пароль")]
        [Required(ErrorMessage = "Введите пароль")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Пароль должен содержать не менее 4 символов и не более 50 символов")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Повтор пароля")]
        [Required(ErrorMessage = "Повторите пароль")]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }
    }
}

