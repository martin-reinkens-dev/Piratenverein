using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mitgliederverwaltung.Migrations
{
    /// <inheritdoc />
    public partial class AddedSpitzname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Spitzname",
                table: "Mitglied",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Spitzname",
                table: "Mitglied");
        }
    }
}
