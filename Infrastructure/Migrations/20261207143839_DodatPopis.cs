using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DodatPopis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Popisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Datum = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Popisi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StavkaPopisa",
                columns: table => new
                {
                    PopisId = table.Column<int>(type: "int", nullable: false),
                    ArtikalId = table.Column<int>(type: "int", nullable: false),
                    IzbrojanaKolicina = table.Column<int>(type: "int", nullable: false),
                    PrethodnoStanje = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StavkaPopisa", x => new { x.PopisId, x.ArtikalId });
                    table.ForeignKey(
                        name: "FK_StavkaPopisa_Artikli_ArtikalId",
                        column: x => x.ArtikalId,
                        principalTable: "Artikli",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StavkaPopisa_Popisi_PopisId",
                        column: x => x.PopisId,
                        principalTable: "Popisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StavkaPopisa_ArtikalId",
                table: "StavkaPopisa",
                column: "ArtikalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StavkaPopisa");

            migrationBuilder.DropTable(
                name: "Popisi");
        }
    }
}
