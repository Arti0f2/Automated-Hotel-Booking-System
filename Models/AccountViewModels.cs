using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class RegisterViewModel
    {
        /// <summary>
        /// View model for registering a new user.
        /// Contains main fields: Email, FullName, Username and passwords.
        /// </summary>
        [Required(ErrorMessage = "Email є обов'язковим")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Вкажіть повне ім'я")]
        [Display(Name = "ПІБ")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Логін є обов'язковим")]
        [Display(Name = "Логін")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Пароль є обов'язковим")]
        [StringLength(100, ErrorMessage = "{0} повинен мати мінімум {2} символів.", MinimumLength = 4)]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Підтвердіть пароль")]
        [Compare("Password", ErrorMessage = "Паролі не співпадають.")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginViewModel
    {
        /// <summary>
        /// View model for user login.
        /// Used on the authentication page.
        /// </summary>
        [Required(ErrorMessage = "Введіть логін або Email")]
        [Display(Name = "Логін")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Введіть пароль")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [Display(Name = "Запам'ятати мене?")]
        public bool RememberMe { get; set; }
    }
}
