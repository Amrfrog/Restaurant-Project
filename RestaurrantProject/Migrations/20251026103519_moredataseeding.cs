using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurrantProject.Migrations
{
    /// <inheritdoc />
    public partial class moredataseeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "IsDeleted", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 4, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Cold&HOt Drinks", false, "Drinks", null },
                    { 5, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Sweet&Sour Desserts", false, "Dessert", null }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "CategoryID", "CreatedAt", "DailyOrderCount", "Description", "ImagePath", "IsAvailable", "IsDeleted", "LastOrderDate", "Name", "PreparingTime", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 16, 4, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Hot espresso with steamed milk and foam", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cappuccino", 10, 55.00m, null },
                    { 17, 4, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Cold milk with espresso over ice", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Iced Latte", 10, 60.00m, null },
                    { 18, 4, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Refreshing cold lemonade with mint", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fresh Lemonade", 10, 45.00m, null },
                    { 19, 4, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Rich creamy cocoa topped with whipped cream", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hot Chocolate", 10, 50.00m, null },
                    { 20, 4, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Cold coffee blended with chocolate syrup and milk", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Iced Mocha", 10, 65.00m, null },
                    { 21, 5, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Warm cake with gooey chocolate center", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chocolate Lava Cake", 10, 85.00m, null },
                    { 22, 5, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Classic creamy cheesecake with berry topping", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cheesecake", 10, 80.00m, null },
                    { 23, 5, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Tangy and sweet lemon custard in a crisp shell", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lemon Tart", 10, 70.00m, null },
                    { 24, 5, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Warm spiced apples with crunchy topping", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Apple Crumble", 10, 75.00m, null },
                    { 25, 5, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Light and airy mango-flavored dessert", null, true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mango Mousse", 10, 65.00m, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
