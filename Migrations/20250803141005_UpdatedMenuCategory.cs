using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OishiBite.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedMenuCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MenuCategories",
                columns: new[] { "Mc_Id", "ImagePath", "ItemCount", "Name" },
                values: new object[] { 4, "/images/categories/desserts.jpg", 1, "Desserts" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuCategories",
                keyColumn: "Mc_Id",
                keyValue: 4);
        }
    }
}
