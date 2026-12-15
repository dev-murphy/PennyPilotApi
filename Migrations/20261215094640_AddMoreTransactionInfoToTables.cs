using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261215094640_AddMoreTransactionInfoToTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions");

        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Currencies_CurrencyCode",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_CurrencyCode",
            table: "Transactions");

        migrationBuilder.DropColumn(
            name: "CurrencyCode",
            table: "Transactions");

        migrationBuilder.RenameColumn(
            name: "Balance",
            table: "Accounts",
            newName: "OriginalBalance");

        migrationBuilder.AlterColumn<Guid>(
            name: "CategoryId",
            table: "Transactions",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.AddColumn<int>(
            name: "BalanceCorrectionType",
            table: "Transactions",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "TransactionType",
            table: "Transactions",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "TransferDirection",
            table: "Transactions",
            type: "integer",
            nullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions");

        migrationBuilder.DropColumn(
            name: "BalanceCorrectionType",
            table: "Transactions");

        migrationBuilder.DropColumn(
            name: "TransactionType",
            table: "Transactions");

        migrationBuilder.DropColumn(
            name: "TransferDirection",
            table: "Transactions");

        migrationBuilder.RenameColumn(
            name: "OriginalBalance",
            table: "Accounts",
            newName: "Balance");

        migrationBuilder.AlterColumn<Guid>(
            name: "CategoryId",
            table: "Transactions",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AddColumn<string>(
            name: "CurrencyCode",
            table: "Transactions",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_CurrencyCode",
            table: "Transactions",
            column: "CurrencyCode");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Currencies_CurrencyCode",
            table: "Transactions",
            column: "CurrencyCode",
            principalTable: "Currencies",
            principalColumn: "Code",
            onDelete: ReferentialAction.Restrict);
    }
}
