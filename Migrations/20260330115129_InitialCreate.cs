using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Final.Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Baskets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    productId = table.Column<int>(type: "int", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Baskets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    nuts = table.Column<bool>(type: "bit", nullable: false),
                    categoryId = table.Column<int>(type: "int", nullable: false),
                    spiciness = table.Column<int>(type: "int", nullable: false),
                    Vegetarian = table.Column<bool>(type: "bit", nullable: false),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Salads" },
                    { 2, "Soups" },
                    { 3, "Chicken-Dishes" },
                    { 4, "Beef-Dishes" },
                    { 5, "Seafood-Dishes" },
                    { 6, "Vegetable-Dishes" },
                    { 7, "Bits&Bites" },
                    { 8, "On-The-Side" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "id", "categoryId", "image", "name", "nuts", "price", "spiciness", "Vegetarian" },
                values: new object[,]
                {
                    { 1, 1, "", "Laab Kai Chicken Salad", true, 10m, 0, false },
                    { 2, 2, "", "Tom Yum Soup", false, 8m, 0, false },
                    { 3, 3, "", "Grilled Chicken Breast", false, 15m, 0, false },
                    { 4, 4, "", "Beef Stroganoff", false, 18m, 0, false },
                    { 5, 5, "", "Garlic Butter Shrimp", false, 20m, 0, false },
                    { 6, 6, "", "Stir-Fried Vegetables", false, 9m, 0, false },
                    { 7, 7, "", "Spring Rolls", false, 6m, 0, false },
                    { 8, 8, "", "French Fries", false, 5m, 0, false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Baskets");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
