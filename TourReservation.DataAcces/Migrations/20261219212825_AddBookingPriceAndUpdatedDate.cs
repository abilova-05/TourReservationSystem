using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourReservation.DataAccess.Migrations
{
    public partial class AddBookingPriceAndUpdatedDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalPrice",
                table: "Bookings",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "Bookings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE b
                SET b.TotalPrice = b.SeatCount * t.Price
                FROM Bookings b
                INNER JOIN Tours t ON b.TourId = t.Id;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "Bookings");
        }
    }
}