using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "ID Бронювання")]
        public string BookingId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата заїзду")]
        public DateTime CheckInDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата виїзду")]
        public DateTime CheckOutDate { get; set; }

        [Display(Name = "Загальна ціна")]
        public double TotalPrice { get; set; }

        [Display(Name = "Статус")]
        public string Status { get; set; } // Pending, Confirmed, Cancelled

        // Зв'язок з Room (M:1)
        public int RoomId { get; set; }
        public virtual Room Room { get; set; }

        // Зв'язок з Guest (M:1)
        public int GuestId { get; set; }
        public virtual Guest Guest { get; set; }

        // Зв'язок з Payment (1:0..1)
        public int? PaymentId { get; set; } // Nullable, оскільки оплата може бути пізніше
        public virtual Payment Payment { get; set; }

        [Display(Name = "Сніданок включено")]
        public bool HasBreakfast { get; set; }
    }
}
