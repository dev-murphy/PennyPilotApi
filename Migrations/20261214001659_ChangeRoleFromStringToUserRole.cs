using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PennyPilotApi.Migrations;

/// <inheritdoc />
public partial class _20261214001659_ChangeRoleFromStringToUserRole : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.Sql("""
        ALTER TABLE "Users" ALTER COLUMN "Role" DROP DEFAULT;
        ALTER TABLE "Users" ALTER COLUMN "Role" TYPE integer
        USING CASE "Role"
          WHEN 'User'   THEN 0
          WHEN 'Admin'  THEN 1
          WHEN 'Editor' THEN 2
          WHEN 'Viewer' THEN 3
          ELSE 0
        END;
        """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.Sql("""
        ALTER TABLE "Users" ALTER COLUMN "Role" DROP DEFAULT;
        ALTER TABLE "Users" ALTER COLUMN "Role" TYPE text
        USING CASE "Role"
          WHEN 0 THEN 'User'
          WHEN 1 THEN 'Admin'
          WHEN 2 THEN 'Editor'
          WHEN 3 THEN 'Viewer'
          ELSE 'User'
        END;
        """);
    }
}
