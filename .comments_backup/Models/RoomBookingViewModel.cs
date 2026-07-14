using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class RoomBookingViewModel
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        public decimal PricePerNight { get; set; }

        [Required(ErrorMessage = "Виберіть дату заїзду")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Виберіть дату виїзду")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(3);

     
        ///========================================================================================
        [Display(Name = "Додати сніданки (15$ / день)")]
        public bool IncludeBreakfast { get; set; }

        [Display(Name = "Додати трансфер з аеропорту (50$ одноразово)")]
        public bool IncludeTransfer { get; set; }

        //[Display(Name = "Спа процедури (100$/раз)")]
        //public bool IncludeSpa { get; set; }

        ///=========================================================================================

        [Required]
        public string PaymentMethod { get; set; } = "Cash"; 

        
        public string? CardNumber { get; set; }
        public string? CardHolder { get; set; }
        public string? ExpiryDate { get; set; }
        public string? CVV { get; set; }
    }
}
