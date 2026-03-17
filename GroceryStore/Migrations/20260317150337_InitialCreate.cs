using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GroceryStore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Login = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Icon", "Name" },
                values: new object[,]
                {
                    { 1, "🥛", "Молочные продукты" },
                    { 2, "🍞", "Хлеб и выпечка" },
                    { 3, "🥩", "Мясо и птица" },
                    { 4, "🍎", "Фрукты и овощи" },
                    { 5, "🥤", "Напитки" },
                    { 6, "🌾", "Бакалея" },
                    { 7, "🧊", "Замороженные продукты" },
                    { 8, "🍫", "Кондитерские изделия" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FullName", "Login", "Password", "Phone", "Role" },
                values: new object[,]
                {
                    { 1, "admin@pyaterochka.ru", "Администратор", "admin", "$2a$11$bx8ugdtLM9eWAP6TH9YJE.bR2N0ZucPhFKAsxL3O9VdLK0ro8oje.", "+7(999)000-00-00", "Admin" },
                    { 2, "ivanov@mail.ru", "Иванов Иван Иванович", "user", "$2a$11$9UYh8QJePCYVU1Rrz1Erj.LyWPnBXR6b4JICp..dAosMqTPqlFF5q", "+7(999)111-11-11", "Client" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "OldPrice", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 1, "Молоко пастеризованное 930мл", "https://via.placeholder.com/300x300.png?text=Молоко", "Молоко «Домик в деревне» 2.5%", 109.99m, 89.99m, 50 },
                    { 2, 1, "Кефир 930мл", "https://via.placeholder.com/300x300.png?text=Кефир", "Кефир «Простоквашино» 1%", null, 79.99m, 40 },
                    { 3, 1, "Сметана 300г", "https://via.placeholder.com/300x300.png?text=Сметана", "Сметана «Домик в деревне» 15%", null, 69.99m, 35 },
                    { 4, 1, "Творог 200г", "https://via.placeholder.com/300x300.png?text=Творог", "Творог «Простоквашино» 5%", 75.00m, 59.99m, 30 },
                    { 5, 1, "Йогурт питьевой 270г", "https://via.placeholder.com/300x300.png?text=Йогурт", "Йогурт «Данон» клубничный", null, 49.99m, 45 },
                    { 6, 2, "Хлеб ржаной 400г", "https://via.placeholder.com/300x300.png?text=Хлеб", "Хлеб «Бородинский»", null, 49.99m, 60 },
                    { 7, 2, "Батон пшеничный 400г", "https://via.placeholder.com/300x300.png?text=Батон", "Батон «Нарезной»", null, 39.99m, 55 },
                    { 8, 2, "Булочки сдобные с маком", "https://via.placeholder.com/300x300.png?text=Булочки", "Булочки с маком (5 шт)", 99.99m, 79.99m, 30 },
                    { 9, 3, "Филе куриной грудки охлаждённое 1кг", "https://via.placeholder.com/300x300.png?text=Курица", "Куриная грудка", 349.99m, 289.99m, 25 },
                    { 10, 3, "Фарш из говядины охлаждённый 500г", "https://via.placeholder.com/300x300.png?text=Фарш", "Фарш говяжий", null, 259.99m, 20 },
                    { 11, 3, "Свинина охлаждённая 1кг", "https://via.placeholder.com/300x300.png?text=Свинина", "Свинина (шейка)", 459.99m, 399.99m, 15 },
                    { 12, 4, "Бананы свежие 1кг", "https://via.placeholder.com/300x300.png?text=Бананы", "Бананы", 99.99m, 79.99m, 100 },
                    { 13, 4, "Помидоры свежие 1кг", "https://via.placeholder.com/300x300.png?text=Помидоры", "Помидоры", null, 149.99m, 45 },
                    { 14, 4, "Яблоки свежие 1кг", "https://via.placeholder.com/300x300.png?text=Яблоки", "Яблоки «Гала»", null, 119.99m, 70 },
                    { 15, 4, "Огурцы свежие 1кг", "https://via.placeholder.com/300x300.png?text=Огурцы", "Огурцы", 139.99m, 109.99m, 50 },
                    { 16, 5, "Напиток газированный", "https://via.placeholder.com/300x300.png?text=Cola", "Coca-Cola 1.5л", 119.99m, 99.99m, 80 },
                    { 17, 5, "Вода питьевая негазированная", "https://via.placeholder.com/300x300.png?text=Вода", "Вода «BonAqua» 1.5л", null, 49.99m, 90 },
                    { 18, 5, "Сок яблочный восстановленный", "https://via.placeholder.com/300x300.png?text=Сок", "Сок «Добрый» яблочный 1л", null, 89.99m, 60 },
                    { 19, 6, "Макаронные изделия 500г", "https://via.placeholder.com/300x300.png?text=Макароны", "Макароны «Barilla» спагетти", null, 129.99m, 40 },
                    { 20, 6, "Рис длиннозёрный 900г", "https://via.placeholder.com/300x300.png?text=Рис", "Рис «Мистраль»", 139.99m, 109.99m, 35 },
                    { 21, 6, "Крупа гречневая 800г", "https://via.placeholder.com/300x300.png?text=Гречка", "Гречка «Увелка»", null, 89.99m, 50 },
                    { 22, 7, "Пельмени из говядины 700г", "https://via.placeholder.com/300x300.png?text=Пельмени", "Пельмени «Сибирская коллекция»", null, 299.99m, 25 },
                    { 23, 7, "Мороженое пломбир 420мл", "https://via.placeholder.com/300x300.png?text=Мороженое", "Мороженое «48 копеек»", 179.99m, 149.99m, 30 },
                    { 24, 8, "Шоколад молочный 100г", "https://via.placeholder.com/300x300.png?text=Шоколад", "Шоколад «Алёнка»", 99.99m, 89.99m, 60 },
                    { 25, 8, "Печенье классическое 200г", "https://via.placeholder.com/300x300.png?text=Печенье", "Печенье «Юбилейное»", null, 69.99m, 55 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UserId",
                table: "CartItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Login",
                table: "Users",
                column: "Login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
