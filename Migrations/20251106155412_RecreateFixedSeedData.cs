using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelBooking_2.Migrations
{
    /// <inheritdoc />
    public partial class RecreateFixedSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Rooms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Guests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalPrice = table.Column<double>(type: "float", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    GuestId = table.Column<int>(type: "int", nullable: false),
                    PaymentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Guests_GuestId",
                        column: x => x.GuestId,
                        principalTable: "Guests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<double>(type: "float", nullable: false),
                    Method = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSuccessful = table.Column<bool>(type: "bit", nullable: false),
                    BookingId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "Іван Коваленко", "0971234567" },
                    { 2, "Олена Зінченко", "0639876543" },
                    { 3, "Андрій Петров", "0501112233" },
                    { 4, "Марія Савчук", "0675554433" },
                    { 5, "Дмитро Мельник", "0937778899" },
                    { 6, "Наталія Кузьменко", "0961213141" },
                    { 7, "Віктор Ткаченко", "0682324252" },
                    { 8, "Яна Лисенко", "0993435363" },
                    { 9, "Олег Грищенко", "0504546474" },
                    { 10, "Катерина Біла", "0635657585" }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "Name", "Rating" },
                values: new object[] { 2, "Kyiv, Kreschatyk St, 1", "Grand Hotel Kyiv", 5 });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Capacity", "HotelId", "IsAvailable", "PricePerNight", "RoomNumber", "Type" },
                values: new object[,]
                {
                    { 1, 1, 1, true, 50.00m, 101, "Single" },
                    { 2, 1, 1, true, 50.00m, 102, "Single" },
                    { 3, 2, 1, true, 85.00m, 201, "Double" },
                    { 4, 2, 1, false, 85.00m, 202, "Double" },
                    { 5, 4, 1, true, 150.00m, 301, "Suite" },
                    { 6, 4, 1, true, 150.00m, 302, "Suite" },
                    { 7, 2, 1, false, 200.00m, 401, "King" },
                    { 8, 2, 1, true, 200.00m, 402, "King" },
                    { 9, 1, 1, true, 50.00m, 103, "Single" },
                    { 10, 2, 1, true, 85.00m, 203, "Double" },
                    { 11, 4, 1, true, 150.00m, 303, "Suite" },
                    { 12, 2, 1, false, 200.00m, 403, "King" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "admin@hotel.com", "adminpass", "Admin", "admin" },
                    { 2, "manager@hotel.com", "managerpass", "Admin", "manager" },
                    { 3, "staff@hotel.com", "staffpass", "Standard", "staff" },
                    { 4, "guest@example.com", "guestpass", "Standard", "guestuser" },
                    { 5, "dev@hotel.com", "devpass", "Admin", "developer" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "BookingId", "CheckInDate", "CheckOutDate", "GuestId", "PaymentId", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, "B001", new DateTime(2025, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 4, "Confirmed", 170.0 },
                    { 2, "B002", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 1, "Confirmed", 50.0 },
                    { 3, "B003", new DateTime(2025, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 7, "Confirmed", 300.0 },
                    { 4, "B004", new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, 3, "Confirmed", 85.0 },
                    { 5, "B005", new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, 12, "Confirmed", 400.0 },
                    { 6, "B006", new DateTime(2025, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 6, 9, "Cancelled", 100.0 },
                    { 7, "B007", new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 7, 10, "Confirmed", 85.0 },
                    { 8, "B008", new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 8, 11, "Confirmed", 150.0 },
                    { 9, "B009", new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 9, 5, "Confirmed", 200.0 },
                    { 10, "B010", new DateTime(2025, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 10, 6, "Pending", 170.0 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "BookingId", "IsSuccessful", "Method", "PaymentDate" },
                values: new object[,]
                {
                    { 1, 170.0, 1, true, "Card", new DateTime(2025, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 50.0, 2, true, "Cash", new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 300.0, 3, true, "Card", new DateTime(2025, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 85.0, 4, true, "Card", new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 400.0, 5, true, "Cash", new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 100.0, 6, true, "Card", new DateTime(2025, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 85.0, 7, true, "Card", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 150.0, 8, true, "Cash", new DateTime(2025, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 200.0, 9, true, "Card", new DateTime(2025, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 170.0, 10, false, "Cash", new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_GuestId",
                table: "Bookings",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BookingId",
                table: "Payments",
                column: "BookingId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Guests");

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Rooms");
        }
    }
}

