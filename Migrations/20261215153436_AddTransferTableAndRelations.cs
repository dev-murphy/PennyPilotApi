using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261215153436_AddTransferTableAndRelations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Accounts_TransferAccountId",
            table: "Transactions");

        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions");

        migrationBuilder.RenameColumn(
            name: "TransferAccountId",
            table: "Transactions",
            newName: "TransferId");

        migrationBuilder.RenameIndex(
            name: "IX_Transactions_TransferAccountId",
            table: "Transactions",
            newName: "IX_Transactions_TransferId");

        migrationBuilder.CreateTable(
            name: "Transfers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SourceAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                DestinationAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceAmount = table.Column<decimal>(type: "numeric", nullable: false),
                DestinationAmount = table.Column<decimal>(type: "numeric", nullable: false),
                TransferDate = table.Column<DateOnly>(type: "date", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Transfers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Transfers_Accounts_DestinationAccountId",
                    column: x => x.DestinationAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Transfers_Accounts_SourceAccountId",
                    column: x => x.SourceAccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Transfers_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Transfers_DestinationAccountId",
            table: "Transfers",
            column: "DestinationAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Transfers_SourceAccountId",
            table: "Transfers",
            column: "SourceAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Transfers_UserId",
            table: "Transfers",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Transfers_TransferId",
            table: "Transactions",
            column: "TransferId",
            principalTable: "Transfers",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions");

        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Transfers_TransferId",
            table: "Transactions");

        migrationBuilder.DropTable(
            name: "Transfers");

        migrationBuilder.RenameColumn(
            name: "TransferId",
            table: "Transactions",
            newName: "TransferAccountId");

        migrationBuilder.RenameIndex(
            name: "IX_Transactions_TransferId",
            table: "Transactions",
            newName: "IX_Transactions_TransferAccountId");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Accounts_TransferAccountId",
            table: "Transactions",
            column: "TransferAccountId",
            principalTable: "Accounts",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
