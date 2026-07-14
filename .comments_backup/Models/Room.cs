using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking_2.Models
{
    public class Room
    {
        public int Id { get; set; } // Первинний ключ
        public int RoomNumber { get; set; }
        public string Type { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal PricePerNight { get; set; }

        public int Capacity { get; set; }

        public bool IsAvailable { get; set; } = true;

        // Зовнішній ключ для зв'язку з Hotel
        public int HotelId { get; set; }
        [ForeignKey("HotelId")]
        public Hotel? Hotel { get; set; } // Навігаційна властивість

        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }

}
