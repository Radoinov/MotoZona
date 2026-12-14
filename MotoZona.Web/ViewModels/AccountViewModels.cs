using System.ComponentModel.DataAnnotations;

namespace MotoZona.Web.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Въведете имейл")]
        [EmailAddress(ErrorMessage = "Невалиден имейл")]
        [Display(Name = "Имейл")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Въведете парола")]
        [DataType(DataType.Password)]
        [Display(Name = "Парола")]
        public string Password { get; set; } = "";

        [Display(Name = "Запомни ме")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Въведете имейл")]
        [EmailAddress(ErrorMessage = "Невалиден имейл")]
        [Display(Name = "Имейл")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Въведете парола")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Паролата трябва да е поне 6 символа")]
        [DataType(DataType.Password)]
        [Display(Name = "Парола")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Повторете паролата")]
        [Compare("Password", ErrorMessage = "Паролите не съвпадат")]
        [DataType(DataType.Password)]
        [Display(Name = "Повтори паролата")]
        public string ConfirmPassword { get; set; } = "";
    }
}
