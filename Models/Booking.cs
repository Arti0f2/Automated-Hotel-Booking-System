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
        public string Status { get; set; } 


        public int RoomId { get; set; }
        public virtual Room Room { get; set; }


        public int GuestId { get; set; }
        public virtual Guest Guest { get; set; }


        public int? PaymentId { get; set; } 
        public virtual Payment Payment { get; set; }

        [Display(Name = "Сніданок включено")]
        public bool HasBreakfast { get; set; }
    }
}

