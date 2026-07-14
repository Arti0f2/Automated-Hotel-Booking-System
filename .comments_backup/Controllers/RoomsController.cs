
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBooking_2.Models;
using HotelBooking_2.Service;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using HotelBooking_2.Patterns;
using HotelBooking_2.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;



namespace HotelBooking_2.Controllers
{
    public class RoomsController : Controller
    {
        private readonly HotelBookingContext _context;
        private readonly IHotelBookingService _bookingService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoomsController(HotelBookingContext context, IHotelBookingService bookingService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _bookingService = bookingService;
            _userManager = userManager;
        }

        // ======================================================================
        // ПУБЛІЧНА ЧАСТИНА
        // ======================================================================

        // GET: /Rooms
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            
            var allRooms = await _context.Rooms.Include(r => r.Bookings).ToListAsync();
            bool statusChanged = false;

            foreach (var room in allRooms)
            {
                
                bool isOccupiedNow = room.Bookings.Any(b =>
                    b.Status != "Cancelled" &&
                    b.CheckInDate.Date <= DateTime.Today &&
                    b.CheckOutDate.Date > DateTime.Today);

                
                bool shouldBeAvailable = !isOccupiedNow;
                if (room.IsAvailable != shouldBeAvailable)
                {
                    room.IsAvailable = shouldBeAvailable;
                    _context.Entry(room).State = EntityState.Modified;
                    statusChanged = true;
                }
            }

            if (statusChanged)
            {
                await _context.SaveChangesAsync();
            }

            
            if (User.Identity.IsAuthenticated)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null)
                {
                    string currentName = currentUser.FullName ?? currentUser.UserName;

                    
                    var userBookedRoomIds = await _context.Bookings
                        .Where(b => b.Guest.Name == currentName &&
                                    b.Status != "Cancelled" &&
                                    b.CheckOutDate > DateTime.Today) 
                        .Select(b => b.RoomId)
                        .Distinct()
                        .ToListAsync();

                    ViewBag.UserBookedRoomIds = userBookedRoomIds;
                }
            }

            
            var roomsForView = await _context.Rooms.Include(r => r.Hotel).ToListAsync();
            return View(roomsForView);
        }

        // GET: /Rooms/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var room = await _context.Rooms
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (room == null) return NotFound();

            return View(room);
        }

        // ======================================================================
        // БРОНЮВАННЯ
        // ======================================================================

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Book(int? id)
        {
            if (id == null) return NotFound();

            var room = await _context.Rooms.Include(r => r.Hotel).FirstOrDefaultAsync(r => r.Id == id);
            if (room == null) return NotFound();

            var model = new RoomBookingViewModel
            {
                RoomId = room.Id,
                RoomNumber = room.RoomNumber.ToString(),
                RoomType = room.Type,
                PricePerNight = room.PricePerNight
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(RoomBookingViewModel model)
        {
            if (model.CheckInDate >= model.CheckOutDate)
            {
                ModelState.AddModelError("", "Дата виїзду має бути пізніше дати заїзду.");
            }

            if (ModelState.IsValid)
            {
                var isOccupied = await _context.Bookings
                    .AnyAsync(b => b.RoomId == model.RoomId
                                   && b.Status != "Cancelled"
                                   && (model.CheckInDate < b.CheckOutDate && model.CheckOutDate > b.CheckInDate));

                if (isOccupied)
                {
                    var existingBooking = await _context.Bookings
                        .Where(b => b.RoomId == model.RoomId && b.CheckOutDate > DateTime.Now)
                        .OrderByDescending(b => b.CheckOutDate)
                        .FirstOrDefaultAsync();

                    string errorMsg = "Ця кімната зайнята на вибрані дати.";
                    if (existingBooking != null)
                    {
                        errorMsg += $" Звільниться: {existingBooking.CheckOutDate.ToShortDateString()}";
                    }

                    ModelState.AddModelError("", errorMsg);
                    return View(model);
                }

                var currentUser = await _userManager.GetUserAsync(User);
                var guest = await _context.Guests.FirstOrDefaultAsync(g => g.Name == currentUser.FullName || g.Name == currentUser.UserName);

                if (guest == null)
                {
                    guest = new Guest
                    {
                        Name = currentUser.FullName ?? currentUser.UserName,
                        Phone = currentUser.PhoneNumber ?? "Не вказано"
                    };
                    _context.Guests.Add(guest);
                    await _context.SaveChangesAsync();
                }

                var days = (model.CheckOutDate - model.CheckInDate).Days;
                if (days == 0) days = 1;

                // --- ЗАСТОСУВАННЯ ПАТЕРНУ ДЕКОРАТОР ---
                // 1. Створюємо базову ціну
                IBookingPrice priceCalculator = new BaseRoomPrice((double)model.PricePerNight, days);

                // 2. Якщо обрано сніданок, "обгортаємо" базову ціну декоратором сніданку
                if (model.IncludeBreakfast)
                {
                    priceCalculator = new BreakfastDecorator(priceCalculator, days);
                }

                // 3. Якщо обрано трансфер, "обгортаємо" ціну декоратором трансферу
                if (model.IncludeTransfer)
                {
                    priceCalculator = new TransferDecorator(priceCalculator);
                }

                //if (model.IncludeSpa)
                //{
                //    priceCalculator = new SpaDecorator(priceCalculator);
                //}


                // 4. Отримуємо фінальну вартість з урахуванням усіх декораторів
                var totalPrice = priceCalculator.GetPrice();


                // ---------------------------------------

                var booking = new Booking
                {
                    BookingId = $"B-{DateTime.Now.Ticks}",
                    RoomId = model.RoomId,
                    GuestId = guest.Id,
                    CheckInDate = model.CheckInDate,
                    CheckOutDate = model.CheckOutDate,
                    TotalPrice = totalPrice,
                    Status = "Confirmed",
                    HasBreakfast = model.IncludeBreakfast
                };

                _context.Add(booking);
                await _context.SaveChangesAsync();

                if (model.PaymentMethod == "Card")
                {
                    var payment = new Payment
                    {
                        BookingId = booking.Id,
                        Amount = totalPrice,
                        Method = "Card",
                        IsSuccessful = true,
                        PaymentDate = DateTime.Now
                    };
                    _context.Payments.Add(payment);
                    booking.PaymentId = payment.Id;
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    booking.Status = "Pending Payment";
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }

                // Оновлення статусу IsAvailable, якщо бронювання активне прямо зараз
                if (model.CheckInDate <= DateTime.Today && model.CheckOutDate > DateTime.Today)
                {
                    var room = await _context.Rooms.FindAsync(model.RoomId);
                    if (room != null)
                    {
                        room.IsAvailable = false;
                        _context.Update(room);
                        await _context.SaveChangesAsync();
                    }
                }

                return RedirectToAction("Index", "Bookings");
            }

            return View(model);
        }

        // ======================================================================
        // АДМІН-ЧАСТИНА
        // ======================================================================

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name");
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RoomNumber,Type,PricePerNight,Capacity,IsAvailable,HotelId")] Room room)
        {
            if (ModelState.IsValid)
            {
                _context.Add(room);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name", room.HotelId);
            return View(room);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return NotFound();
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name", room.HotelId);
            return View(room);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RoomNumber,Type,PricePerNight,Capacity,IsAvailable,HotelId")] Room room)
        {
            if (id != room.Id) return NotFound();

            var hasPaidBookings = await _context.Bookings.AnyAsync(b => b.RoomId == id && b.PaymentId != null);
            if (hasPaidBookings)
            {
                TempData["Error"] = "Неможливо редагувати кімнату з оплаченими бронюваннями.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(room);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RoomExists(room.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["HotelId"] = new SelectList(_context.Hotels, "Id", "Name", room.HotelId);
            return View(room);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var room = await _context.Rooms.Include(r => r.Hotel).FirstOrDefaultAsync(m => m.Id == id);
            if (room == null) return NotFound();
            return View(room);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms.Include(r => r.Bookings).FirstOrDefaultAsync(r => r.Id == id);

            if (room != null)
            {
                bool hasActiveBookings = room.Bookings.Any(b => b.Status == "Confirmed" && b.CheckOutDate >= DateTime.UtcNow);

                if (hasActiveBookings)
                {
                    TempData["Error"] = "Неможливо видалити кімнату, оскільки для неї існують активні бронювання.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Rooms.Remove(room);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QueryResults()
        {
            // 1. Список доступних Double кімнат
            var availableDoubles = await _context.Rooms
                .Where(r => r.Type == "Double" && r.IsAvailable)
                .ToListAsync();

            // 2. Загальний дохід за 30 днів
            var monthlyRevenue = await _context.Payments
                .Where(p => p.IsSuccessful && p.PaymentDate >= DateTime.Now.AddDays(-30))
                .SumAsync(p => p.Amount);

            // 3. Останній доданий гість
            var lastGuest = await _context.Guests.OrderByDescending(g => g.Id).FirstOrDefaultAsync();

            
            const string userEmailToUpdate = "admin@hotel.com";

            // Знаходимо користувача через Set<ApplicationUser>
            var updatedUser = await _context.Set<ApplicationUser>().SingleOrDefaultAsync(u => u.Email == userEmailToUpdate);

            // 4. Активні бронювання (для таблиці)
            var activeBookingsRaw = await _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .Where(b => b.Status == "Confirmed" && b.CheckOutDate > DateTime.Now)
                .ToListAsync();

            // Перетворюємо в список анонімних об'єктів для View
            var activeBookings = activeBookingsRaw.Select(b => new {
                BookingId = b.BookingId,
                RoomNumber = b.Room.RoomNumber,
                RoomType = b.Room.Type,
                GuestName = b.Guest.Name,
                GuestPhone = b.Guest.Phone,
                CheckIn = b.CheckInDate.ToShortDateString(),
                CheckOut = b.CheckOutDate.ToShortDateString()
            }).ToList<object>();

            // Заповнюємо ViewBag
            ViewBag.AvailableDoubles = availableDoubles;
            ViewBag.MonthlyRevenue = (double)monthlyRevenue;
            ViewBag.LastGuestAdded = lastGuest;
            ViewBag.UpdatedUser = updatedUser; // Тепер це ApplicationUser
            ViewBag.UpdateStatus = true;
            ViewBag.ActiveBookings = activeBookings;

            return View();
        }

        private bool RoomExists(int id)
        {
            return _context.Rooms.Any(e => e.Id == id);
        }
    }
    
}