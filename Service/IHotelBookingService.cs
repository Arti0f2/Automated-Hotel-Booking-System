using HotelBooking_2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace HotelBooking_2.Service
{
    public interface IHotelBookingService
    {
        // 1. Фільтрація: знайти доступні кімнати певного типу
        Task<List<Room>> FindAvailableRoomsByTypeAsync(string type);

        // 2. Агрегація: обчислити загальний дохід за останній місяць
        Task<double> CalculateMonthlyRevenueAsync();

        // 3. CRUD (Add): додати нового гостя
        Task AddNewGuestAsync(Guest newGuest);

        // 4. CRUD (Find & Update): знайти користувача за логіном і оновити його пароль
        Task<bool> UpdateUserPasswordAsync(string email, string newPasswordHash);

        // 5. Join/Projection: знайти всі активні бронювання з деталями кімнати та гостя
        Task<List<object>> GetActiveBookingsWithDetailsAsync();
    }
}
