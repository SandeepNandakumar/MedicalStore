using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalStore.Migrations
{
    public partial class RenameTableToMedicines : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename the table from MedcineDetails -> Medicines
            migrationBuilder.RenameTable(
                name: "MedcineDetails",
                newName: "Medicines");

            // Add Description column
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Medicines",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            // Add UserId column
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Medicines",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove UserId column
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Medicines");

            // Remove Description column
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Medicines");

            // Rename table back to MedcineDetails
            migrationBuilder.RenameTable(
                name: "Medicines",
                newName: "MedcineDetails");
        }
    }
}
