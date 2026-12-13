using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261213174532_AddRefreshTokenFamily : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "FamilyExpiresAt",
            table: "RefreshTokens",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<Guid>(
            name: "FamilyId",
            table: "RefreshTokens",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_FamilyId",
            table: "RefreshTokens",
            column: "FamilyId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_RefreshTokens_FamilyId",
            table: "RefreshTokens");

        migrationBuilder.DropColumn(
            name: "FamilyExpiresAt",
            table: "RefreshTokens");

        migrationBuilder.DropColumn(
            name: "FamilyId",
            table: "RefreshTokens");
    }
}
