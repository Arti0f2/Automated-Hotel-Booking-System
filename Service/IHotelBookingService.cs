using HotelBooking_2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace HotelBooking_2.Service
{
    public interface IHotelBookingService
    {
        /// <summary>
        /// Find available rooms of the specified type.
        /// </summary>
        Task<List<Room>> FindAvailableRoomsByTypeAsync(string type);

        /// <summary>
        /// Calculate total revenue for the last 30 days.
        /// </summary>
        Task<double> CalculateMonthlyRevenueAsync();

        /// <summary>
        /// Add a new guest to the system.
        /// </summary>
        Task AddNewGuestAsync(Guest newGuest);

        /// <summary>
        /// Update a user's password by email. Returns true if the update succeeded.
        /// </summary>
        Task<bool> UpdateUserPasswordAsync(string email, string newPasswordHash);

        /// <summary>
        /// Get active bookings with room and guest details.
        /// </summary>
        Task<List<object>> GetActiveBookingsWithDetailsAsync();
    }
}

