using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Panzio.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Guests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    RegisteredAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "decimal(10, 2)", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                    table.CheckConstraint("CK_RoomType_Capacity", "[Capacity] BETWEEN 1 AND 10");
                    table.CheckConstraint("CK_RoomType_PricePerNight", "[PricePerNight] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Number = table.Column<string>(type: "TEXT", nullable: false),
                    Floor = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GuestId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomId = table.Column<int>(type: "INTEGER", nullable: false),
                    CheckIn = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    CheckOut = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(12, 2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.CheckConstraint("CK_Booking_Dates", "[CheckOut] > [CheckIn]");
                    table.CheckConstraint("CK_Booking_NumberOfGuests", "[NumberOfGuests] >= 1");
                    table.CheckConstraint("CK_Booking_TotalPrice", "[TotalPrice] >= 0");
                    table.ForeignKey(
                        name: "FK_Bookings_Guests_GuestId",
                        column: x => x.GuestId,
                        principalTable: "Guests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookingId = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.CheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "anna.kovacs@example.hu", "Kovács Anna", "+36 30 111 2233", new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "peter.nagy@example.hu", "Nagy Péter", "+36 20 222 3344", new DateTime(2026, 9, 10, 12, 30, 0, 0, DateTimeKind.Utc) },
                    { 3, "eszter.szabo@example.hu", "Szabó Eszter", null, new DateTime(2026, 9, 15, 14, 15, 0, 0, DateTimeKind.Utc) },
                    { 4, "gabor.toth@example.hu", "Tóth Gábor", "+36 70 444 5566", new DateTime(2026, 9, 25, 9, 45, 0, 0, DateTimeKind.Utc) },
                    { 5, "julia.varga@example.hu", "Varga Júlia", "+36 30 777 8899", new DateTime(2026, 10, 1, 16, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 1, "Kényelmes egyágyas szoba utcai vagy udvari kilátással.", "Egyágyas", 18000m },
                    { 2, 4, "Tágas családi szoba pótágyazási lehetőséggel.", "Családi", 42000m },
                    { 3, 6, "Kétlégterű apartman nappalival és teakonyhával.", "Apartman", 65000m }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "IsAvailable", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, "101", 1 },
                    { 2, 1, true, "102", 1 },
                    { 3, 1, false, "103", 1 },
                    { 4, 2, true, "201", 2 },
                    { 5, 2, true, "202", 2 },
                    { 6, 2, true, "203", 2 },
                    { 7, 3, true, "301", 3 },
                    { 8, 3, true, "302", 3 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 10, 1), new DateOnly(2026, 10, 4), new DateTime(2026, 9, 20, 8, 0, 0, 0, DateTimeKind.Utc), 1, 1, 1, "CheckedOut", 54000m },
                    { 2, new DateOnly(2026, 10, 10), new DateOnly(2026, 10, 13), new DateTime(2026, 9, 28, 11, 20, 0, 0, DateTimeKind.Utc), 2, 3, 4, "CheckedOut", 126000m },
                    { 3, new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 5), new DateTime(2026, 10, 15, 15, 0, 0, 0, DateTimeKind.Utc), 3, 4, 7, "CheckedOut", 195000m },
                    { 4, new DateOnly(2026, 11, 15), new DateOnly(2026, 11, 17), new DateTime(2026, 11, 1, 9, 10, 0, 0, DateTimeKind.Utc), 4, 1, 2, "Cancelled", 0m },
                    { 5, new DateOnly(2026, 12, 8), new DateOnly(2026, 12, 11), new DateTime(2026, 11, 20, 13, 40, 0, 0, DateTimeKind.Utc), 5, 4, 5, "CheckedIn", 126000m },
                    { 6, new DateOnly(2026, 12, 9), new DateOnly(2026, 12, 12), new DateTime(2026, 11, 25, 17, 5, 0, 0, DateTimeKind.Utc), 1, 5, 8, "CheckedIn", 195000m },
                    { 7, new DateOnly(2026, 12, 15), new DateOnly(2026, 12, 18), new DateTime(2026, 12, 1, 10, 30, 0, 0, DateTimeKind.Utc), 2, 1, 1, "Confirmed", 54000m },
                    { 8, new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 23), new DateTime(2026, 12, 2, 14, 0, 0, 0, DateTimeKind.Utc), 3, 2, 4, "Confirmed", 126000m },
                    { 9, new DateOnly(2026, 12, 27), new DateOnly(2026, 12, 30), new DateTime(2026, 12, 5, 16, 45, 0, 0, DateTimeKind.Utc), 4, 4, 6, "Pending", 126000m },
                    { 10, new DateOnly(2027, 1, 2), new DateOnly(2027, 1, 5), new DateTime(2026, 12, 7, 18, 15, 0, 0, DateTimeKind.Utc), 5, 6, 7, "Pending", 195000m }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Tiszta, csendes szoba, kiváló ár-érték arány.", new DateTime(2026, 10, 5, 10, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 2, 2, "Kényelmes volt a családnak, bőséges reggeli.", new DateTime(2026, 10, 14, 11, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 3, 3, "Hatalmas apartman, nagyon segítőkész személyzet.", new DateTime(2026, 11, 6, 9, 30, 0, 0, DateTimeKind.Utc), 5 },
                    { 4, 4, "Lemondás után gyors ügyintézés.", new DateTime(2026, 11, 18, 15, 20, 0, 0, DateTimeKind.Utc), 3 }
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
                name: "IX_Reviews_BookingId",
                table: "Reviews",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Guests");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
