using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomUserManagement.Migrations
{
    /// <inheritdoc />
    public partial class LagtTillIsPublished : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                schema: "CstUserMngt",
                table: "ForumThreads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "CstUserMngt",
                table: "ForumThreads",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublished",
                schema: "CstUserMngt",
                table: "ForumThreads");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "CstUserMngt",
                table: "ForumThreads");
        }
    }
}
