


//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using HotelBooking_2.Models;
//using HotelBooking_2.Data;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using System;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;

//namespace HotelBooking_2.Controllers
//{

//    [Authorize]
//    public class PaymentsController : Controller
//    {
//        private readonly HotelBookingContext _context;

//        private readonly UserManager<ApplicationUser> _userManager;

//        public PaymentsController(HotelBookingContext context, UserManager<ApplicationUser> userManager)
//        {
//            _context = context;
//            _userManager = userManager;
//        }

//        // ======================================================================
//        // ОПЛАТА (Доступно звичайним користувачам)
//        // ======================================================================

//        [HttpGet]
//        public async Task<IActionResult> Pay(int? bookingId)
//        {
//            if (bookingId == null) return NotFound();

//            var booking = await _context.Bookings.Include(b => b.Guest).FirstOrDefaultAsync(b => b.Id == bookingId);
//            if (booking == null) return NotFound();


//            if (!User.IsInRole("Admin"))
//            {
//                var currentUser = await _userManager.GetUserAsync(User);
//                string currentName = currentUser.FullName ?? currentUser.UserName;


//                if (booking.Guest.Name != currentName)
//                {
//                    return RedirectToAction("AccessDenied", "Account");
//                }
//            }

//            if (booking.PaymentId.HasValue)
//            {
//                return RedirectToAction("Details", "Bookings", new { id = booking.Id });
//            }

//            var model = new PaymentProcessingViewModel
//            {
//                BookingId = booking.Id,
//                Amount = booking.TotalPrice
//            };

//            return View(model);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Pay(PaymentProcessingViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var booking = await _context.Bookings.FindAsync(model.BookingId);
//                if (booking == null) return NotFound();

//                var payment = new Payment
//                {
//                    BookingId = booking.Id,
//                    Amount = model.Amount,
//                    Method = "Card (Online)",
//                    IsSuccessful = true,
//                    PaymentDate = DateTime.Now
//                };

//                _context.Payments.Add(payment);
//                await _context.SaveChangesAsync();

//                booking.PaymentId = payment.Id;
//                booking.Status = "Confirmed";
//                _context.Update(booking);
//                await _context.SaveChangesAsync();

//                return RedirectToAction("Details", "Bookings", new { id = booking.Id });
//            }

//            return View(model);
//        }

//        // ======================================================================
//        // ПЕРЕГЛЯД 
//        // ======================================================================

//        public async Task<IActionResult> Index()
//        {
//            var paymentsQuery = _context.Payments.Include(p => p.Booking).ThenInclude(b => b.Guest).AsQueryable();

//            if (!User.IsInRole("Admin"))
//            {

//                var currentUser = await _userManager.GetUserAsync(User);
//                string currentName = currentUser.FullName ?? currentUser.UserName;
//                paymentsQuery = paymentsQuery.Where(p => p.Booking.Guest.Name == currentName);
//            }

//            return View(await paymentsQuery.OrderByDescending(p => p.PaymentDate).ToListAsync());
//        }

//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();
//            var payment = await _context.Payments.Include(p => p.Booking).ThenInclude(b => b.Guest).FirstOrDefaultAsync(m => m.Id == id);
//            if (payment == null) return NotFound();


//            if (!User.IsInRole("Admin"))
//            {
//                var currentUser = await _userManager.GetUserAsync(User);
//                string currentName = currentUser.FullName ?? currentUser.UserName;
//                if (payment.Booking.Guest.Name != currentName) return RedirectToAction("AccessDenied", "Account");
//            }

//            return View(payment);
//        }

//        // ======================================================================
//        // АДМІН-ЧАСТИНА (Створення, Редагування, Видалення)
//        // ======================================================================

//        [Authorize(Roles = "Admin")]
//        public IActionResult Create()
//        {
//            var bookingsWithoutPayment = _context.Bookings.Where(b => !_context.Payments.Any(p => p.BookingId == b.Id))
//                .Select(b => new { b.Id, Display = $"{b.BookingId} (Check-in: {b.CheckInDate:d})" });
//            ViewData["BookingId"] = new SelectList(bookingsWithoutPayment, "Id", "Display");
//            return View();
//        }

//        [Authorize(Roles = "Admin")]
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Payment payment)
//        {
//            if (payment.PaymentDate == DateTime.MinValue) payment.PaymentDate = DateTime.UtcNow;
//            if (ModelState.IsValid)
//            {
//                _context.Add(payment);
//                var booking = await _context.Bookings.FindAsync(payment.BookingId);
//                if (booking != null) { booking.PaymentId = payment.Id; _context.Update(booking); }
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            return View(payment);
//        }

//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();
//            var payment = await _context.Payments.FindAsync(id);
//            if (payment == null) return NotFound();
//            ViewData["BookingId"] = new SelectList(_context.Bookings, "Id", "BookingId", payment.BookingId);
//            return View(payment);
//        }

//        [Authorize(Roles = "Admin")]
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, Payment payment)
//        {
//            if (id != payment.Id) return NotFound();
//            if (ModelState.IsValid)
//            {
//                try { _context.Update(payment); await _context.SaveChangesAsync(); }
//                catch (DbUpdateConcurrencyException) { if (!PaymentExists(payment.Id)) return NotFound(); else throw; }
//                return RedirectToAction(nameof(Index));
//            }
//            return View(payment);
//        }

//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();
//            var payment = await _context.Payments.Include(p => p.Booking).FirstOrDefaultAsync(m => m.Id == id);
//            if (payment == null) return NotFound();
//            return View(payment);
//        }

//        [Authorize(Roles = "Admin")]
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var payment = await _context.Payments.FindAsync(id);
//            if (payment != null)
//            {
//                _context.Payments.Remove(payment);
//                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.PaymentId == id);
//                if (booking != null) { booking.PaymentId = null; _context.Update(booking); }
//            }
//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool PaymentExists(int id) => _context.Payments.Any(e => e.Id == id);
//    }
//}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBooking_2.Models;
using HotelBooking_2.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking_2.Controllers
{
    // ВИПРАВЛЕНО: Дозволяємо доступ всім зареєстрованим, а не тільки Адміну
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly HotelBookingContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymentsController(HotelBookingContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ======================================================================
        // ОПЛАТА (Доступно користувачам)
        // ======================================================================

        [HttpGet]
        public async Task<IActionResult> Pay(int? bookingId)
        {
            if (bookingId == null) return NotFound();

            var booking = await _context.Bookings.Include(b => b.Guest).FirstOrDefaultAsync(b => b.Id == bookingId);
            if (booking == null) return NotFound();

            // Перевірка: чи це бронювання поточного користувача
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
                return RedirectToAction("Details", "Bookings", new { id = booking.Id });
            }

            var model = new PaymentProcessingViewModel
            {
                BookingId = booking.Id,
                Amount = booking.TotalPrice
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(PaymentProcessingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var booking = await _context.Bookings.FindAsync(model.BookingId);
                if (booking == null) return NotFound();

                var payment = new Payment
                {
                    BookingId = booking.Id,
                    Amount = model.Amount,
                    Method = "Card (Online)",
                    IsSuccessful = true,
                    PaymentDate = DateTime.Now
                };

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                booking.PaymentId = payment.Id;
                booking.Status = "Confirmed";
                _context.Update(booking);
                await _context.SaveChangesAsync();

                return RedirectToAction("Details", "Bookings", new { id = booking.Id });
            }

            return View(model);
        }

        // ======================================================================
        // АДМІН-ЧАСТИНА (Тільки для Адміна)
        // ======================================================================

        // Звичайний користувач не повинен бачити весь список оплат, тільки свої (або взагалі не бачити цей Index)
        public async Task<IActionResult> Index()
        {
            var paymentsQuery = _context.Payments.Include(p => p.Booking).ThenInclude(b => b.Guest).AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                string currentName = currentUser.FullName ?? currentUser.UserName;
                paymentsQuery = paymentsQuery.Where(p => p.Booking.Guest.Name == currentName);
            }

            return View(await paymentsQuery.OrderByDescending(p => p.PaymentDate).ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var payment = await _context.Payments.Include(p => p.Booking).FirstOrDefaultAsync(m => m.Id == id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            // Логіка створення оплати вручну (для адміна)
            var bookingsWithoutPayment = _context.Bookings.Where(b => !_context.Payments.Any(p => p.BookingId == b.Id))
                .Select(b => new { b.Id, Display = $"{b.BookingId} (Check-in: {b.CheckInDate:d})" });
            ViewData["BookingId"] = new SelectList(bookingsWithoutPayment, "Id", "Display");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Payment payment)
        {
            if (payment.PaymentDate == DateTime.MinValue) payment.PaymentDate = DateTime.UtcNow;
            if (ModelState.IsValid)
            {
                _context.Add(payment);
                var booking = await _context.Bookings.FindAsync(payment.BookingId);
                if (booking != null) { booking.PaymentId = payment.Id; _context.Update(booking); }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(payment);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null) return NotFound();
            ViewData["BookingId"] = new SelectList(_context.Bookings, "Id", "BookingId", payment.BookingId);
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Payment payment)
        {
            if (id != payment.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(payment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(payment);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var payment = await _context.Payments.Include(p => p.Booking).FirstOrDefaultAsync(m => m.Id == id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.PaymentId == id);
                if (booking != null) { booking.PaymentId = null; _context.Update(booking); }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}