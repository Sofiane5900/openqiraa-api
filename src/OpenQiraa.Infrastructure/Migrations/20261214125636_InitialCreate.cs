using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenQiraa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArabicLetters = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lemmas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArabicText = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Definition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RootId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lemmas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lemmas_Roots_RootId",
                        column: x => x.RootId,
                        principalTable: "Roots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserLemmas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LemmaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StatusChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLemmas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLemmas_Lemmas_LemmaId",
                        column: x => x.LemmaId,
                        principalTable: "Lemmas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Words",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArabicText = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LemmaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Words", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Words_Lemmas_LemmaId",
                        column: x => x.LemmaId,
                        principalTable: "Lemmas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lemmas_RootId",
                table: "Lemmas",
                column: "RootId");

            migrationBuilder.CreateIndex(
                name: "IX_Roots_ArabicLetters",
                table: "Roots",
                column: "ArabicLetters",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserLemmas_LemmaId",
                table: "UserLemmas",
                column: "LemmaId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLemmas_UserId_LemmaId",
                table: "UserLemmas",
                columns: new[] { "UserId", "LemmaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Words_LemmaId",
                table: "Words",
                column: "LemmaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserLemmas");

            migrationBuilder.DropTable(
                name: "Words");

            migrationBuilder.DropTable(
                name: "Lemmas");

            migrationBuilder.DropTable(
                name: "Roots");
        }
    }
}
