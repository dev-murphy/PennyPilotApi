using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261213030500_AddCountryAndPrecisionToCurrencyModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<List<string>>(
            name: "Country",
            table: "Currencies",
            type: "text[]",
            nullable: false);

        migrationBuilder.AddColumn<int>(
            name: "Precision",
            table: "Currencies",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Country",
            table: "Currencies");

        migrationBuilder.DropColumn(
            name: "Precision",
            table: "Currencies");
    }
}
