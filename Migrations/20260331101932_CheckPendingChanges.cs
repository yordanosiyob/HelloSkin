using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomUserManagement.Migrations
{
    /// <inheritdoc />
    public partial class CheckPendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                schema: "CstUserMngt",
                table: "Products");


            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                schema: "CstUserMngt",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Categories",
                schema: "CstUserMngt",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                schema: "CstUserMngt",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                schema: "CstUserMngt",
                table: "Products",
                column: "CategoryId",
                principalSchema: "CstUserMngt",
                principalTable: "Categories",
                principalColumn: "Id"
        );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                schema: "CstUserMngt",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Categories",
                schema: "CstUserMngt");

            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                schema: "CstUserMngt",
                table: "Products");

            

            migrationBuilder.DropColumn(
                name: "CategoryId",
                schema: "CstUserMngt",
                table: "Products");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                schema: "CstUserMngt",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
