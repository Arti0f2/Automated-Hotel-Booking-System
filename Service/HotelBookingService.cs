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

        public HotelBookingService(HotelBookingContext context)
        {
            _context = context;
        }

        // ======================================================================
        // ЗАПИТ 1: ВІДБІР ДАНИХ ЗА УМОВОЮ 
        // Знайти всі доступні кімнати вказаного типу.
        // ======================================================================
        public async Task<List<Room>> FindAvailableRoomsByTypeAsync(string type)
        {
            return await _context.Rooms
                .Where(r => r.Type == type && r.IsAvailable)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }

        // ======================================================================
        // ЗАПИТ 2: УЗАГАЛЬНЕННЯ ДАНИХ (АГРЕГАЦІЯ)
        // Обчислити загальний дохід  за останні 30 днів.
        // ======================================================================
        public async Task<double> CalculateMonthlyRevenueAsync()
        {
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

            
            var totalRevenue = await _context.Payments
                .Where(p => p.PaymentDate >= thirtyDaysAgo && p.IsSuccessful)
                .SumAsync(p => p.Amount); // Агрегаційна функція Sum

            return totalRevenue;
        }

        // ======================================================================
        // ЗАПИТ 3: CRUD (ДОПОВНЕННЯ/ЗМІНА/ВИЛУЧЕННЯ - Доповнення)
        // Додати нового гостя до таблиці Guest.
        // ======================================================================
        public async Task AddNewGuestAsync(Guest newGuest)
        {
            
            newGuest.Name = newGuest.Name.Trim();
            newGuest.Phone = newGuest.Phone.Trim();

            _context.Guests.Add(newGuest);
            await _context.SaveChangesAsync();
        }

        // ======================================================================
        // ЗАПИТ 4: CRUD (ЗМІНА/ВИЛУЧЕННЯ - Зміна та Відбір за логіном)
        // Знайти користувача за email (логіном) та змінити його пароль.
        // ======================================================================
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

        // ======================================================================
        // ЗАПИТ 5: ЗВ'ЯЗУВАННЯ ТА ПРОЕКЦІЯ ДАНИХ 
        // Вивести список активних бронювань з деталями (Кімната, Гість).
        // ======================================================================
        public async Task<List<object>> GetActiveBookingsWithDetailsAsync()
        {
            //var now = DateTime.UtcNow;

            var activeBookings = await _context.Bookings
                .Where(b => b.Status == "Confirmed")
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .Select(b => new                 {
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
