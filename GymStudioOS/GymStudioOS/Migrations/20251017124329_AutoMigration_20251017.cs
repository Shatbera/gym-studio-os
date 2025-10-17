using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymStudioOS.Migrations
{
    /// <inheritdoc />
    public partial class AutoMigration_20251017 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Classes");

            migrationBuilder.RenameColumn(
                name: "DefaultDurationMinutes",
                table: "Classes",
                newName: "DefaultCapacity");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "DefaultDuration",
                table: "Classes",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultDuration",
                table: "Classes");

            migrationBuilder.RenameColumn(
                name: "DefaultCapacity",
                table: "Classes",
                newName: "DefaultDurationMinutes");

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Classes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
