using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Biblioteka.Migrations
{
    /// <inheritdoc />
    public partial class DodanaPosudba : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Posudbe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Clan = table.Column<string>(type: "TEXT", nullable: false),
                    DatumPosudbe = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    DatumVracanja = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    KnjigaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posudbe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Posudbe_Knjige_KnjigaId",
                        column: x => x.KnjigaId,
                        principalTable: "Knjige",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Posudbe_KnjigaId",
                table: "Posudbe",
                column: "KnjigaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Posudbe");
        }
    }
}
