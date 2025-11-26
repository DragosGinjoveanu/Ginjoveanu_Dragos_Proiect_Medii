using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectMediiRestaurant.Migrations
{
    /// <inheritdoc />
    public partial class UniqueRecipeConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Recipe_MenuItemID",
                table: "Recipe");

            migrationBuilder.CreateIndex(
                name: "IX_Recipe_MenuItemID_IngredientID",
                table: "Recipe",
                columns: new[] { "MenuItemID", "IngredientID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Recipe_MenuItemID_IngredientID",
                table: "Recipe");

            migrationBuilder.CreateIndex(
                name: "IX_Recipe_MenuItemID",
                table: "Recipe",
                column: "MenuItemID");
        }
    }
}
