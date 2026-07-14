using HotelBooking_2.Data;
using HotelBooking_2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;



namespace HotelBooking_2.Service
{
    public class HotelBookingService : IHotelBookingService
    {
        private readonly HotelBookingContext _context;

        /// <summary>
        /// Service that provides booking-related operations.
        /// Performs queries, aggregations and CRUD operations over the data context.
        /// </summary>
        public HotelBookingService(HotelBookingContext context)
        {
            _context = context;
        }


        public async Task<List<Room>> FindAvailableRoomsByTypeAsync(string type)
        {
            return await _context.Rooms
                .Where(r => r.Type == type && r.IsAvailable)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<double> CalculateMonthlyRevenueAsync()
        {
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);


            var totalRevenue = await _context.Payments
                .Where(p => p.PaymentDate >= thirtyDaysAgo && p.IsSuccessful)
                .SumAsync(p => p.Amount); 

            return totalRevenue;
        }

        public async Task AddNewGuestAsync(Guest newGuest)
        {

            newGuest.Name = newGuest.Name.Trim();
            newGuest.Phone = newGuest.Phone.Trim();

            _context.Guests.Add(newGuest);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateUserPasswordAsync(string email, string newPasswordHash)
        {
            var user = await _context.Users
                .SingleOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return false;
            }

            user.PasswordHash = newPasswordHash;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<object>> GetActiveBookingsWithDetailsAsync()
        {


            var activeBookings = await _context.Bookings
                .Where(b => b.Status == "Confirmed")
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .Select(b => new
                {
                    BookingId = b.BookingId,
                    CheckIn = b.CheckInDate.ToShortDateString(),
                    CheckOut = b.CheckOutDate.ToShortDateString(),
                    RoomNumber = b.Room.RoomNumber,
                    RoomType = b.Room.Type,
                    GuestName = b.Guest.Name,
                    GuestPhone = b.Guest.Phone
                })
                .ToListAsync();


            return activeBookings.Cast<object>().ToList();
        }
    }
}

