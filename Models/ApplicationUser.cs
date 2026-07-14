using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class ApplicationUser : IdentityUser<int>
    {

        [StringLength(100)]
        public string FullName { get; set; } = "Користувач";



        public string Role { get; set; } = "Standard";
    }
}

