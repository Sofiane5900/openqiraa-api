using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenQiraa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBooksAndPublishers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DailyVocabularyProgress",
                table: "DailyVocabularyProgress");

            migrationBuilder.RenameTable(
                name: "DailyVocabularyProgress",
                newName: "DailyVocabularyProgresses");

            migrationBuilder.RenameIndex(
                name: "IX_DailyVocabularyProgress_UserId_Date",
                table: "DailyVocabularyProgresses",
                newName: "IX_DailyVocabularyProgresses_UserId_Date");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DailyVocabularyProgresses",
                table: "DailyVocabularyProgresses",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Publishers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    License = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OriginalAuthor = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publishers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    PublisherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoverUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Publishers_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "Publishers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_PublisherId_Title",
                table: "Books",
                columns: new[] { "PublisherId", "Title" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Publishers_Name",
                table: "Publishers",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Publishers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DailyVocabularyProgresses",
                table: "DailyVocabularyProgresses");

            migrationBuilder.RenameTable(
                name: "DailyVocabularyProgresses",
                newName: "DailyVocabularyProgress");

            migrationBuilder.RenameIndex(
                name: "IX_DailyVocabularyProgresses_UserId_Date",
                table: "DailyVocabularyProgress",
                newName: "IX_DailyVocabularyProgress_UserId_Date");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DailyVocabularyProgress",
                table: "DailyVocabularyProgress",
                column: "Id");
        }
    }
}
