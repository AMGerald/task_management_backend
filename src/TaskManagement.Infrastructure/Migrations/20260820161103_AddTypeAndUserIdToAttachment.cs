using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTypeAndUserIdToAttachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "attachment",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "attachment",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_attachment_UserId",
                table: "attachment",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_attachment_user_UserId",
                table: "attachment",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_attachment_user_UserId",
                table: "attachment");

            migrationBuilder.DropIndex(
                name: "IX_attachment_UserId",
                table: "attachment");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "attachment");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "attachment");
        }
    }
}
