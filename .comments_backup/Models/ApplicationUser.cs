using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        // Ця властивість потрібна для Program.cs (створення адміна) та UsersController
        [StringLength(100)]
        public string FullName { get; set; } = "Користувач";

        // Ця властивість потрібна для UsersController (щоб уникнути помилки CS1061 при зверненні user.Role)
        // Хоча в ідеальному Identity роль зберігається окремо, ми залишаємо це поле для сумісності з вашим поточним контролером.
        public string Role { get; set; } = "Standard";
    }
}
