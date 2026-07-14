using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class PaymentProcessingViewModel
    {
        public int BookingId { get; set; }

        [Display(Name = "Сума до сплати")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "Введіть номер картки")]
        [Display(Name = "Номер картки")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Введіть власника")]
        [Display(Name = "Власник картки")]
        public string CardHolder { get; set; }

        [Required(ErrorMessage = "Введіть термін дії")]
        [Display(Name = "Термін дії (MM/YY)")]
        public string ExpiryDate { get; set; }

        [Required(ErrorMessage = "Введіть CVV")]
        public string CVV { get; set; }
    }
}

