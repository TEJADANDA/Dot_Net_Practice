using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace learningapi.Migrations
{
    /// <inheritdoc />
    public partial class AddColourToPhones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Colour",
                table: "Phones",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Colour",
                table: "Phones");
        }
    }
}
