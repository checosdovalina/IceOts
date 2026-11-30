using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtsEval.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UserLocalProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LocalCustomFields",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Preferences",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: "Español · America/Costa_Rica");

            migrationBuilder.AddColumn<string>(
                name: "ProfileNotes",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "LocalCustomFields", table: "AspNetUsers");
            migrationBuilder.DropColumn(name: "Preferences", table: "AspNetUsers");
            migrationBuilder.DropColumn(name: "ProfileNotes", table: "AspNetUsers");
        }
    }
}
