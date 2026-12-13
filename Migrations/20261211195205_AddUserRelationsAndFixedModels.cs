using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261211195205_AddUserRelationsAndFixedModels : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Type",
            table: "Transactions");

        // Keep existing category ownership: rename OwnerUserId -> UserId and make it nullable.
        migrationBuilder.RenameColumn(
            name: "OwnerUserId",
            table: "Categories",
            newName: "UserId");

        migrationBuilder.AlterColumn<Guid>(
            name: "UserId",
            table: "Categories",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        // Empty GUIDs and owners that no longer exist become NULL (shared/system categories),
        // so the new FK to Users can be created.
        migrationBuilder.Sql("""
            UPDATE "Categories" c
            SET "UserId" = NULL
            WHERE c."UserId" = '00000000-0000-0000-0000-000000000000'
               OR NOT EXISTS (SELECT 1 FROM "Users" u WHERE u."Id" = c."UserId");
            """);

        // Postgres can't implicitly cast text -> integer; map existing values to the TransactionType enum.
        migrationBuilder.Sql("""
            ALTER TABLE "Categories"
            ALTER COLUMN "Type" TYPE integer
            USING CASE lower(trim("Type"))
                WHEN 'income' THEN 0
                WHEN 'expense' THEN 1
                WHEN 'balancecorrection' THEN 2
                ELSE CASE WHEN "Type" ~ '^\d+$' THEN "Type"::integer ELSE 1 END
            END;
            """);

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_CategoryId",
            table: "Transactions",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_UserId",
            table: "Transactions",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_UserId",
            table: "Categories",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Accounts_Users_UserId",
            table: "Accounts",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Users_UserId",
            table: "Transactions",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Accounts_Users_UserId",
            table: "Accounts");

        migrationBuilder.DropForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories");

        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Categories_CategoryId",
            table: "Transactions");

        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Users_UserId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_CategoryId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_UserId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Categories_UserId",
            table: "Categories");

        migrationBuilder.DropIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts");

        migrationBuilder.Sql("""
            UPDATE "Categories"
            SET "UserId" = '00000000-0000-0000-0000-000000000000'
            WHERE "UserId" IS NULL;
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "UserId",
            table: "Categories",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.RenameColumn(
            name: "UserId",
            table: "Categories",
            newName: "OwnerUserId");

        migrationBuilder.AddColumn<int>(
            name: "Type",
            table: "Transactions",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("""
            ALTER TABLE "Categories"
            ALTER COLUMN "Type" TYPE text
            USING CASE "Type"
                WHEN 0 THEN 'Income'
                WHEN 1 THEN 'Expense'
                WHEN 2 THEN 'BalanceCorrection'
                ELSE "Type"::text
            END;
            """);
    }
}
