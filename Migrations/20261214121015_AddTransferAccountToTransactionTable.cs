using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261214121015_AddTransferAccountToTransactionTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "TransferAccountId",
            table: "Transactions",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_TransferAccountId",
            table: "Transactions",
            column: "TransferAccountId");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Accounts_TransferAccountId",
            table: "Transactions",
            column: "TransferAccountId",
            principalTable: "Accounts",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Accounts_TransferAccountId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_TransferAccountId",
            table: "Transactions");

        migrationBuilder.DropColumn(
            name: "TransferAccountId",
            table: "Transactions");
    }
}
