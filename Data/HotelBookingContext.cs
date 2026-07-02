using Microsoft.EntityFrameworkCore;
using HotelBooking_2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace HotelBooking_2.Data
{
    public class HotelBookingContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public HotelBookingContext(DbContextOptions<HotelBookingContext> options)
            : base(options)
        {
        }

        // Властивості DbSet для кожної моделі, яка відповідатиме таблиці в БД
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // DbSet<User> ВИДАЛЕНО, оскільки тепер використовується IdentityDbContext
        public DbSet<Booking> Bookings { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Важливо: IdentityDbContext вимагає виклику base.OnModelCreating(modelBuilder); першим
            base.OnModelCreating(modelBuilder);

            // Запобігаємо конфліктам з назвами таблиць Identity, якщо потрібно
            // Наприклад: modelBuilder.HasDefaultSchema("Identity"); 
            // Identity за замовчуванням використовує таблиці AspNetUsers, AspNetRoles, тощо.

            // Зв'язок 1:1 між Booking та Payment (PaymentId може бути null)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .OnDelete(DeleteBehavior.Cascade)
                .HasForeignKey<Payment>(p => p.BookingId)
                .IsRequired(false); // Оплата не є обов'язковою при створенні бронювання



            // A. Hotel (Додана модель)
            modelBuilder.Entity<Hotel>().HasData(
                new Hotel { Id = 2, Name = "Grand Hotel Kyiv", Address = "Kyiv, Kreschatyk St, 1", Rating = 5 }
            );

            // B. Rooms (12 рядків)
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, HotelId = 1, RoomNumber = 101, Type = "Single", PricePerNight = 50.00m, Capacity = 1, IsAvailable = true },
                new Room { Id = 2, HotelId = 1, RoomNumber = 102, Type = "Single", PricePerNight = 50.00m, Capacity = 1, IsAvailable = true },
                new Room { Id = 3, HotelId = 1, RoomNumber = 201, Type = "Double", PricePerNight = 85.00m, Capacity = 2, IsAvailable = true },
                new Room { Id = 4, HotelId = 1, RoomNumber = 202, Type = "Double", PricePerNight = 85.00m, Capacity = 2, IsAvailable = false },
                new Room { Id = 5, HotelId = 1, RoomNumber = 301, Type = "Suite", PricePerNight = 150.00m, Capacity = 4, IsAvailable = true },
                new Room { Id = 6, HotelId = 1, RoomNumber = 302, Type = "Suite", PricePerNight = 150.00m, Capacity = 4, IsAvailable = true },
                new Room { Id = 7, HotelId = 1, RoomNumber = 401, Type = "King", PricePerNight = 200.00m, Capacity = 2, IsAvailable = false },
                new Room { Id = 8, HotelId = 1, RoomNumber = 402, Type = "King", PricePerNight = 200.00m, Capacity = 2, IsAvailable = true },
                new Room { Id = 9, HotelId = 1, RoomNumber = 103, Type = "Single", PricePerNight = 50.00m, Capacity = 1, IsAvailable = true },
                new Room { Id = 10, HotelId = 1, RoomNumber = 203, Type = "Double", PricePerNight = 85.00m, Capacity = 2, IsAvailable = true },
                new Room { Id = 11, HotelId = 1, RoomNumber = 303, Type = "Suite", PricePerNight = 150.00m, Capacity = 4, IsAvailable = true },
                new Room { Id = 12, HotelId = 1, RoomNumber = 403, Type = "King", PricePerNight = 200.00m, Capacity = 2, IsAvailable = false }
            );

            // C. Users (Дані для User.cs - ТЕПЕР ВИДАЛЕНО, щоб не конфліктувало з Identity)
            // Початкові дані для користувачів Identity повинні створюватися в Program.cs або Seed.
            /*
            modelBuilder.Entity<ApplicationUser>().HasData(
                // ПРИМІТКА: Для Identity тут потрібні хешовані паролі та Id
            );
            */

            // D. Guests (10 рядків)
            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "Іван Коваленко", Phone = "0971234567" },
                new Guest { Id = 2, Name = "Олена Зінченко", Phone = "0639876543" },
                new Guest { Id = 3, Name = "Андрій Петров", Phone = "0501112233" },
                new Guest { Id = 4, Name = "Марія Савчук", Phone = "0675554433" },
                new Guest { Id = 5, Name = "Дмитро Мельник", Phone = "0937778899" },
                new Guest { Id = 6, Name = "Наталія Кузьменко", Phone = "0961213141" },
                new Guest { Id = 7, Name = "Віктор Ткаченко", Phone = "0682324252" },
                new Guest { Id = 8, Name = "Яна Лисенко", Phone = "0993435363" },
                new Guest { Id = 9, Name = "Олег Грищенко", Phone = "0504546474" },
                new Guest { Id = 10, Name = "Катерина Біла", Phone = "0635657585" }
            );

            // E. Payments (10 рядків)
            modelBuilder.Entity<Payment>().HasData(
                new Payment { Id = 1, Amount = 170.00, Method = "Card", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 20), BookingId = 1 },
                new Payment { Id = 2, Amount = 50.00, Method = "Cash", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 15), BookingId = 2 },
                new Payment { Id = 3, Amount = 300.00, Method = "Card", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 23), BookingId = 3 },
                new Payment { Id = 4, Amount = 85.00, Method = "Card", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 10), BookingId = 4 },
                new Payment { Id = 5, Amount = 400.00, Method = "Cash", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 24), BookingId = 5 },
                new Payment { Id = 6, Amount = 100.00, Method = "Card", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 18), BookingId = 6 },
                new Payment { Id = 7, Amount = 85.00, Method = "Card", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 5), BookingId = 7 },
                new Payment { Id = 8, Amount = 150.00, Method = "Cash", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 22), BookingId = 8 },
                new Payment { Id = 9, Amount = 200.00, Method = "Card", IsSuccessful = true, PaymentDate = new DateTime(2025, 10, 11), BookingId = 9 },
                new Payment { Id = 10, Amount = 170.00, Method = "Cash", IsSuccessful = false, PaymentDate = new DateTime(2025, 10, 24), BookingId = 10 }
            );

            // F. Bookings (10 рядків)
            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, BookingId = "B001", RoomId = 4, GuestId = 1, PaymentId = 1, TotalPrice = 170.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 23), CheckOutDate = new DateTime(2025, 10, 25) }, // Завершено
                new Booking { Id = 2, BookingId = "B002", RoomId = 1, GuestId = 2, PaymentId = 2, TotalPrice = 50.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 26), CheckOutDate = new DateTime(2025, 10, 27) }, // Майбутнє
                new Booking { Id = 3, BookingId = "B003", RoomId = 7, GuestId = 3, PaymentId = 3, TotalPrice = 300.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 22), CheckOutDate = new DateTime(2025, 10, 27) }, // АКТИВНЕ
                new Booking { Id = 4, BookingId = "B004", RoomId = 3, GuestId = 4, PaymentId = 4, TotalPrice = 85.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 9), CheckOutDate = new DateTime(2025, 10, 10) }, // Завершено
                new Booking { Id = 5, BookingId = "B005", RoomId = 12, GuestId = 5, PaymentId = 5, TotalPrice = 400.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 24), CheckOutDate = new DateTime(2025, 10, 28) }, // АКТИВНЕ
                new Booking { Id = 6, BookingId = "B006", RoomId = 9, GuestId = 6, PaymentId = 6, TotalPrice = 100.00, Status = "Cancelled", CheckInDate = new DateTime(2025, 10, 17), CheckOutDate = new DateTime(2025, 10, 19) }, // Скасовано
                new Booking { Id = 7, BookingId = "B007", RoomId = 10, GuestId = 7, PaymentId = 7, TotalPrice = 85.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 3), CheckOutDate = new DateTime(2025, 10, 4) }, // Завершено
                new Booking { Id = 8, BookingId = "B008", RoomId = 11, GuestId = 8, PaymentId = 8, TotalPrice = 150.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 30), CheckOutDate = new DateTime(2025, 11, 2) }, // Майбутнє
                new Booking { Id = 9, BookingId = "B009", RoomId = 5, GuestId = 9, PaymentId = 9, TotalPrice = 200.00, Status = "Confirmed", CheckInDate = new DateTime(2025, 10, 10), CheckOutDate = new DateTime(2025, 10, 12) }, // Завершено
                new Booking { Id = 10, BookingId = "B010", RoomId = 6, GuestId = 10, PaymentId = 10, TotalPrice = 170.00, Status = "Pending", CheckInDate = new DateTime(2025, 11, 4), CheckOutDate = new DateTime(2025, 11, 5) } // Очікує оплати
            );
        }
    }
}