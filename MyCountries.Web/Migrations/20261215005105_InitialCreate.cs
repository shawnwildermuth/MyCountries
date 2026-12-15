using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyCountries.Web.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
  /// <inheritdoc />
  protected override void Up(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.CreateTable(
        name: "ShareLinks",
        columns: table => new
        {
          OwnerId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
          ShareId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_ShareLinks", x => x.OwnerId);
        });

    migrationBuilder.CreateTable(
        name: "Visits",
        columns: table => new
        {
          Id = table.Column<int>(type: "int", nullable: false)
                .Annotation("SqlServer:Identity", "1, 1"),
          Country = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
          City = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
          VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
          ForWork = table.Column<bool>(type: "bit", nullable: false),
          ForFun = table.Column<bool>(type: "bit", nullable: false),
          Notes = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
          Duration = table.Column<int>(type: "int", nullable: false),
          FirstVisit = table.Column<bool>(type: "bit", nullable: false),
          OwnerId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Visits", x => x.Id);
        });

    migrationBuilder.CreateIndex(
        name: "IX_ShareLinks_ShareId",
        table: "ShareLinks",
        column: "ShareId",
        unique: true);

    migrationBuilder.CreateIndex(
        name: "IX_Visits_OwnerId",
        table: "Visits",
        column: "OwnerId");
  }

  /// <inheritdoc />
  protected override void Down(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.DropTable(
        name: "ShareLinks");

    migrationBuilder.DropTable(
        name: "Visits");
  }
}
