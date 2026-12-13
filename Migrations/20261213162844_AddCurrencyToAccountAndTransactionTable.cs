using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261213162844_AddCurrencyToAccountAndTransactionTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Transactions_AccountId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts");

        migrationBuilder.RenameColumn(
            name: "Currency",
            table: "Transactions",
            newName: "CurrencyCode");

        migrationBuilder.RenameColumn(
            name: "Currency",
            table: "Accounts",
            newName: "CurrencyCode");

        migrationBuilder.AddUniqueConstraint(
            name: "AK_Currencies_Code",
            table: "Currencies",
            column: "Code");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_AccountId_UserId",
            table: "Transactions",
            columns: new[] { "AccountId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_CurrencyCode",
            table: "Transactions",
            column: "CurrencyCode");

        migrationBuilder.CreateIndex(
            name: "IX_Currencies_Code",
            table: "Currencies",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_CurrencyCode",
            table: "Accounts",
            column: "CurrencyCode");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Accounts_Currencies_CurrencyCode",
            table: "Accounts",
            column: "CurrencyCode",
            principalTable: "Currencies",
            principalColumn: "Code",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Currencies_CurrencyCode",
            table: "Transactions",
            column: "CurrencyCode",
            principalTable: "Currencies",
            principalColumn: "Code",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Accounts_Currencies_CurrencyCode",
            table: "Accounts");

        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Currencies_CurrencyCode",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_AccountId_UserId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_CurrencyCode",
            table: "Transactions");

        migrationBuilder.DropUniqueConstraint(
            name: "AK_Currencies_Code",
            table: "Currencies");

        migrationBuilder.DropIndex(
            name: "IX_Currencies_Code",
            table: "Currencies");

        migrationBuilder.DropIndex(
            name: "IX_Accounts_CurrencyCode",
            table: "Accounts");

        migrationBuilder.DropIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts");

        migrationBuilder.RenameColumn(
            name: "CurrencyCode",
            table: "Transactions",
            newName: "Currency");

        migrationBuilder.RenameColumn(
            name: "CurrencyCode",
            table: "Accounts",
            newName: "Currency");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_AccountId",
            table: "Transactions",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts",
            column: "UserId",
            unique: true);
    }
}
