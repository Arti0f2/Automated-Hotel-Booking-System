using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;


namespace HotelBooking_2.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]

        public string PasswordHash { get; set; }

        // Роль: "Admin" або "Standard"
        public string Role { get; set; } = "Standard";
    }

    //public class ApplicationUser : IdentityUser<int> // Використовуємо int для Id
    //{
    //    // Властивості Username та Email вже успадковані від IdentityUser.
    //    // Ми можемо додати сюди будь-які додаткові властивості, які потрібні для вашого додатку.

    //    // Зберігаємо властивість Role, якщо вона використовується в інших частинах вашого коду 
    //    // або для міграції, хоча Identity надає вбудовану систему ролей.
    //    public string Role { get; set; } = "Standard";
    //}


    //public class ApplicationUser : IdentityUser<int>
    //{
    //    // Властивість Role, яку використовує UsersController (вирішує CS0117/CS1061)
    //    public string Role { get; set; } = "Standard";
    //}
}
