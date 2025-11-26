using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectMediiRestaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddAddressToSupplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Supplier",
                type: "TEXT",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Supplier");
        }
    }
}
