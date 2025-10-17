using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymStudioOS.Migrations
{
    /// <inheritdoc />
    public partial class BranchCardDetailsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "ClosingTime",
                table: "GymBranches",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "GymBranches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "OpeningTime",
                table: "GymBranches",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClosingTime",
                table: "GymBranches");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "GymBranches");

            migrationBuilder.DropColumn(
                name: "OpeningTime",
                table: "GymBranches");
        }
    }
}
