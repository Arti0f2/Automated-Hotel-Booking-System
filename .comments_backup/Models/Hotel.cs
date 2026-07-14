using System.ComponentModel.DataAnnotations;

namespace HotelBooking_2.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва готелю є обов'язковою.")] // Обов'язкове поле
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Адреса є обов'язковою.")]
        public string Address { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Рейтинг має бути від 1 до 5.")] // Обмеження діапазону
        public int Rating { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
