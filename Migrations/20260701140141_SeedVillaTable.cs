using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MagicVilla.Migrations
{
    /// <inheritdoc />
    public partial class SeedVillaTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Villas",
                columns: new[] { "Id", "Amenity", "CreatedDate", "Details", "ImageUrl", "Name", "Occupancy", "Rate", "Sqft", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "", new DateTime(2026, 7, 1, 21, 1, 40, 693, DateTimeKind.Local).AddTicks(2500), "This is a beautiful villa with a pool view.", "", "Pool View", 4, 400.0, 500, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "", new DateTime(2026, 7, 1, 21, 1, 40, 716, DateTimeKind.Local).AddTicks(4930), "This is a beautiful villa with a beach view.", "", "Beach View", 6, 600.0, 700, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Fireplace, Mountain View Balcony, Bathtub, Wine Cellar", new DateTime(2026, 7, 1, 21, 1, 40, 716, DateTimeKind.Local).AddTicks(4940), "Ẩn mình giữa rừng thông thơ mộng, khí hậu trong lành, thiết kế phong cách châu Âu ấm cúng.", "https://placehold.co/600x400", "Luxury Mountain Chalet", 4, 350.0, 450, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Rooftop Pool, Private Elevator, Sauna, 24/7 Butler Service", new DateTime(2026, 7, 1, 21, 1, 40, 716, DateTimeKind.Local).AddTicks(4940), "Căn biệt thự tầng thượng đẳng cấp bậc nhất với tầm nhìn 360 độ toàn cảnh thành phố và biển.", "https://placehold.co/600x400", "Imperial Penthouse Suite", 8, 950.0, 1200, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Organic Garden, Bicycle Free, Yoga Deck, Nature Trail", new DateTime(2026, 7, 1, 21, 1, 40, 716, DateTimeKind.Local).AddTicks(4950), "Dành cho những ai yêu thiên nhiên, không gian yên tĩnh tuyệt đối, sử dụng năng lượng xanh.", "https://placehold.co/600x400", "Eco Forest Retreat", 2, 250.0, 350, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
