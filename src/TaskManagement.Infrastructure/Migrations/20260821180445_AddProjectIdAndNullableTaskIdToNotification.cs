using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectIdAndNullableTaskIdToNotification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TaskId",
                table: "notification",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "notification",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_notification_ProjectId",
                table: "notification",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_notification_project_ProjectId",
                table: "notification",
                column: "ProjectId",
                principalTable: "project",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_notification_project_ProjectId",
                table: "notification");

            migrationBuilder.DropIndex(
                name: "IX_notification_ProjectId",
                table: "notification");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "notification");

            migrationBuilder.AlterColumn<int>(
                name: "TaskId",
                table: "notification",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }
    }
}
