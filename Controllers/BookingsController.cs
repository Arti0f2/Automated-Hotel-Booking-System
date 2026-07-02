
using HotelBooking_2.Data;
using HotelBooking_2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize] 
public class BookingsController : Controller
{
    private readonly HotelBookingContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BookingsController(HotelBookingContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Guest)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();

        
        if (!User.IsInRole("Admin"))
        {
            var currentUser = await _userManager.GetUserAsync(User);
            string currentName = currentUser.FullName ?? currentUser.UserName;
            if (booking.Guest.Name != currentName)
            {
                return RedirectToAction("AccessDenied", "Account");
            }
        }

        
        if (booking.PaymentId.HasValue)
        {
            TempData["Error"] = "Неможливо скасувати оплачене бронювання. Зверніться до адміністратора.";
            return RedirectToAction(nameof(Index));
        }

        // Скасування
        booking.Status = "Cancelled";
        _context.Update(booking);

        // Звільнення кімнати
        var room = await _context.Rooms.FindAsync(booking.RoomId);
        if (room != null)
        {
            room.IsAvailable = true;
            _context.Update(room);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    // GET: Bookings
    public async Task<IActionResult> Index()
    {
        var bookingsQuery = _context.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .AsQueryable();

        
        if (User.IsInRole("Admin"))
        {
           
        }
        else
        {
             
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null)
            {
                
                string searchName = currentUser.FullName ?? currentUser.UserName;

                bookingsQuery = bookingsQuery.Where(b => b.Guest.Name == searchName);
            }
            else
            {
                return View(new List<Booking>());
            }
        }

        var bookings = await bookingsQuery
            .OrderByDescending(b => b.CheckInDate)
            .ToListAsync();

        return View(bookings);
    }

    // GET: Bookings/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var booking = await _context.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (booking == null) return NotFound();

        
        if (!User.IsInRole("Admin"))
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var currentName = currentUser.FullName ?? currentUser.UserName;
            if (booking.Guest.Name != currentName)
            {
                return RedirectToAction("AccessDenied", "Account");
            }
        }

        return View(booking);
    }


    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "Name");
        ViewData["RoomId"] = new SelectList(_context.Rooms.Where(r => r.IsAvailable).ToList(), "Id", "RoomNumber");
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Booking booking)
    {
        if (ModelState.IsValid)
        {
            if (string.IsNullOrEmpty(booking.BookingId)) booking.BookingId = $"B{_context.Bookings.Count() + 1:D3}";
            _context.Add(booking);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "Name", booking.GuestId);
        ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "RoomNumber", booking.RoomId);
        return View(booking);
    }

    // GET: Bookings/Edit/5 (Тільки Адмін)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();
        ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "Name", booking.GuestId);
        ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "RoomNumber", booking.RoomId);
        return View(booking);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Booking booking)
    {
        if (id != booking.Id) return NotFound();
        ModelState.Remove("Payment");
        if (ModelState.IsValid)
        {
            try { _context.Update(booking); await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!BookingExists(booking.Id)) return NotFound(); else throw; }
            return RedirectToAction(nameof(Index));
        }
        ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "Name", booking.GuestId);
        ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "RoomNumber", booking.RoomId);
        return View(booking);
    }

    // GET: Bookings/Delete/5 (Тільки Адмін)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var booking = await _context.Bookings.Include(b => b.Guest).Include(b => b.Room).FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null) return NotFound();
        return View(booking);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null) { _context.Bookings.Remove(booking); }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookingExists(int id) => _context.Bookings.Any(e => e.Id == id);


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveBreakfast(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();

        // 1. Захист: чи дійсно є сніданок?
        if (!booking.HasBreakfast)
        {
            TempData["Error"] = "У цьому бронюванні немає сніданку.";
            return RedirectToAction(nameof(Index));
        }

        // 2. Захист: чи вже була оплата?
        if (booking.PaymentId != null)
        {
            TempData["Error"] = "Неможливо змінити послуги: бронювання вже оплачено.";
            return RedirectToAction(nameof(Index));
        }

        // 3. Рахуємо дні і віднімаємо вартість (15$ за кожен день)
        int days = (booking.CheckOutDate - booking.CheckInDate).Days;
        if (days == 0) days = 1;

        booking.TotalPrice -= (15.0 * days);
        booking.HasBreakfast = false; // Вимикаємо прапорець, щоб не відняли ще раз

        _context.Update(booking);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Сніданок успішно відмінено! Суму до оплати зменшено.";
        return RedirectToAction(nameof(Index));
    }
}