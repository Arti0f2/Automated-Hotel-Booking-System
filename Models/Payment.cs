using System;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Сума")]
        public double Amount { get; set; }

        [Display(Name = "Метод оплати")]
        public string Method { get; set; } 

        [DataType(DataType.Date)]
        [Display(Name = "Дата платежу")]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "Успішно")]
        public bool IsSuccessful { get; set; }


        public int BookingId { get; set; }
        public virtual Booking Booking { get; set; }
    }
}

