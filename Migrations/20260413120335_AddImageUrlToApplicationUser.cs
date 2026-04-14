using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomUserManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddImageUrlToApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                schema: "CstUserMngt",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                schema: "CstUserMngt",
                table: "Users");
        }
    }
}
