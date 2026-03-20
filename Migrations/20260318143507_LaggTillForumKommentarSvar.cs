using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomUserManagement.Migrations
{
    /// <inheritdoc />
    public partial class LaggTillForumKommentarSvar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentCommentId",
                schema: "CstUserMngt",
                table: "ForumComments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentCommentId",
                schema: "CstUserMngt",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ForumComments_ParentCommentId",
                schema: "CstUserMngt",
                table: "ForumComments",
                column: "ParentCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ParentCommentId",
                schema: "CstUserMngt",
                table: "Comments",
                column: "ParentCommentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Comments_ParentCommentId",
                schema: "CstUserMngt",
                table: "Comments",
                column: "ParentCommentId",
                principalSchema: "CstUserMngt",
                principalTable: "Comments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumComments_ForumComments_ParentCommentId",
                schema: "CstUserMngt",
                table: "ForumComments",
                column: "ParentCommentId",
                principalSchema: "CstUserMngt",
                principalTable: "ForumComments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Comments_ParentCommentId",
                schema: "CstUserMngt",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumComments_ForumComments_ParentCommentId",
                schema: "CstUserMngt",
                table: "ForumComments");

            migrationBuilder.DropIndex(
                name: "IX_ForumComments_ParentCommentId",
                schema: "CstUserMngt",
                table: "ForumComments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_ParentCommentId",
                schema: "CstUserMngt",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "ParentCommentId",
                schema: "CstUserMngt",
                table: "ForumComments");

            migrationBuilder.DropColumn(
                name: "ParentCommentId",
                schema: "CstUserMngt",
                table: "Comments");
        }
    }
}
