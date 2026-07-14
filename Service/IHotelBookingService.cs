using HotelBooking_2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace HotelBooking_2.Service
{
    public interface IHotelBookingService
    {
        Task<List<Room>> FindAvailableRoomsByTypeAsync(string type);
        Task<double> CalculateMonthlyRevenueAsync();
        Task AddNewGuestAsync(Guest newGuest);
        Task<bool> UpdateUserPasswordAsync(string email, string newPasswordHash);
        Task<List<object>> GetActiveBookingsWithDetailsAsync();
    }
}

