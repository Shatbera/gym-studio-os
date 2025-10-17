using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymStudioOS.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureClassSessionDeleteBehavior : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSessions_AspNetUsers_TrainerId",
                table: "ClassSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassSessions_Classes_ClassId",
                table: "ClassSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassSessions_GymBranches_BranchId",
                table: "ClassSessions");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSessions_AspNetUsers_TrainerId",
                table: "ClassSessions",
                column: "TrainerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSessions_Classes_ClassId",
                table: "ClassSessions",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSessions_GymBranches_BranchId",
                table: "ClassSessions",
                column: "BranchId",
                principalTable: "GymBranches",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSessions_AspNetUsers_TrainerId",
                table: "ClassSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassSessions_Classes_ClassId",
                table: "ClassSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassSessions_GymBranches_BranchId",
                table: "ClassSessions");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSessions_AspNetUsers_TrainerId",
                table: "ClassSessions",
                column: "TrainerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSessions_Classes_ClassId",
                table: "ClassSessions",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSessions_GymBranches_BranchId",
                table: "ClassSessions",
                column: "BranchId",
                principalTable: "GymBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
