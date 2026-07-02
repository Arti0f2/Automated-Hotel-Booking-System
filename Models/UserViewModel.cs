using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть логін")]
        [Display(Name = "Логін")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть Email")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Роль")]
        public string Role { get; set; } = "Standard";

        
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string? PasswordHash { get; set; }
    }
}
