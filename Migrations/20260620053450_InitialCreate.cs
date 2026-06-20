using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcommercApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    Orders = table.Column<int>(type: "int", nullable: false),
                    FreeShipping = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "FreeShipping", "ImageUrl", "Name", "Orders", "OriginalPrice", "Price", "Rating", "Stock" },
                values: new object[,]
                {
                    { 1, "Electronics", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lorem ipsum dolor sit amet, consectetur adipiscing elit.", true, "https://via.placeholder.com/300x300?text=Canon+Camera", "Canon Camera EOS 2000, Black 10x zoom", 154, 1128.00m, 998.00m, 7.5, 50 },
                    { 2, "Electronics", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", true, "https://via.placeholder.com/300x300?text=GoPro", "GoPro HERO6 4K Action Camera - Black", 154, 1128.00m, 998.00m, 7.5, 30 },
                    { 3, "Electronics", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", true, "https://via.placeholder.com/300x300?text=MacBook", "Apple MacBook Pro 16 inch", 200, 1499.00m, 1299.00m, 9.0, 20 },
                    { 4, "Smartphones", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", true, "https://via.placeholder.com/300x300?text=Samsung", "Samsung Galaxy S21 Ultra", 320, 999.00m, 799.00m, 8.5, 100 },
                    { 5, "Mobile accessory", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", true, "https://via.placeholder.com/300x300?text=Apple+Watch", "Apple Watch Series 7", 180, 499.00m, 399.00m, 8.0, 75 },
                    { 6, "Mobile accessory", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.", true, "https://via.placeholder.com/300x300?text=Sony+Headphones", "Sony WH-1000XM4 Headphones", 250, 349.00m, 299.00m, 9.5, 60 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@shop.com", "Admin", "$2a$11$8K1p/a0dURXAm7QiTRqFve0nf5x6lDqYZl6RD6P3hzG3UE3aSpUDi", "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
