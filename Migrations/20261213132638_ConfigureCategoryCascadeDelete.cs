using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261213132638_ConfigureCategoryCascadeDelete : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories");

        migrationBuilder.AddForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories");

        migrationBuilder.AddForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id");
    }
}
