using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261213150632_AddAccountToTransactionTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Accounts_Id_UserId",
            table: "Accounts");

        migrationBuilder.DropIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts");

        migrationBuilder.AddColumn<Guid>(
            name: "AccountId",
            table: "Transactions",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_AccountId",
            table: "Transactions",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts",
            column: "UserId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Accounts_AccountId",
            table: "Transactions",
            column: "AccountId",
            principalTable: "Accounts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Accounts_AccountId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_AccountId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts");

        migrationBuilder.DropColumn(
            name: "AccountId",
            table: "Transactions");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_Id_UserId",
            table: "Accounts",
            columns: new[] { "Id", "UserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts",
            column: "UserId");
    }
}
