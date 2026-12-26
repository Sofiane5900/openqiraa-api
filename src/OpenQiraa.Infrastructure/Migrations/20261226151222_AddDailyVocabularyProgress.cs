using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenQiraa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyVocabularyProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyVocabularyProgress",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    KnownLemmaCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyVocabularyProgress", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyVocabularyProgress_UserId_Date",
                table: "DailyVocabularyProgress",
                columns: new[] { "UserId", "Date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyVocabularyProgress");
        }
    }
}
