using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panzio.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueGuestEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.CreateIndex(
                name: "IX_Guests_Email",
                table: "Guests",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Guests_Email",
                table: "Guests");

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[] { 4, 4, "Lemondás után gyors ügyintézés.", new DateTime(2026, 11, 18, 15, 20, 0, 0, DateTimeKind.Utc), 3 });
        }
    }
}
