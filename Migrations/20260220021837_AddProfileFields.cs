using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomUserManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "CstUserMngt",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BirthDate",
                schema: "CstUserMngt",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "CstUserMngt",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                schema: "CstUserMngt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BirthDate",
                schema: "CstUserMngt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "CstUserMngt",
                table: "Users");
        }
    }
}
