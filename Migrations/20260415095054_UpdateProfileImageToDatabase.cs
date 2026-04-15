using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomUserManagement.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProfileImageToDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                schema: "CstUserMngt",
                table: "Users",
                newName: "ProfileImageContentType");

            migrationBuilder.AddColumn<byte[]>(
                name: "ProfileImageData",
                schema: "CstUserMngt",
                table: "Users",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfileImageData",
                schema: "CstUserMngt",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "ProfileImageContentType",
                schema: "CstUserMngt",
                table: "Users",
                newName: "ImageUrl");
        }
    }
}
