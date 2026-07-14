using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace HotelBooking_2.Models
{
    public class Guest
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ім'я Гостя")]
        public string Name { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }


        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}

