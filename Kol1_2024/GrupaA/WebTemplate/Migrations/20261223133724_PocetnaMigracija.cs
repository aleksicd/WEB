using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class PocetnaMigracija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "B",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Adresa = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_B", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "K",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naslov = table.Column<string>(type: "TEXT", nullable: false),
                    Autor = table.Column<string>(type: "TEXT", nullable: false),
                    GodIzdavanja = table.Column<int>(type: "INTEGER", nullable: false),
                    Izdavac = table.Column<string>(type: "TEXT", nullable: false),
                    ISBN = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_K", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BibliotekaKnjiga",
                columns: table => new
                {
                    BibliotekeID = table.Column<int>(type: "INTEGER", nullable: false),
                    KnjigeID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BibliotekaKnjiga", x => new { x.BibliotekeID, x.KnjigeID });
                    table.ForeignKey(
                        name: "FK_BibliotekaKnjiga_B_BibliotekeID",
                        column: x => x.BibliotekeID,
                        principalTable: "B",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BibliotekaKnjiga_K_KnjigeID",
                        column: x => x.KnjigeID,
                        principalTable: "K",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IK",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DatumIzdavanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DatumVracanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BibliotekaFK = table.Column<int>(type: "INTEGER", nullable: true),
                    KnjigaFK = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IK", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IK_B_BibliotekaFK",
                        column: x => x.BibliotekaFK,
                        principalTable: "B",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_IK_K_KnjigaFK",
                        column: x => x.KnjigaFK,
                        principalTable: "K",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BibliotekaKnjiga_KnjigeID",
                table: "BibliotekaKnjiga",
                column: "KnjigeID");

            migrationBuilder.CreateIndex(
                name: "IX_IK_BibliotekaFK",
                table: "IK",
                column: "BibliotekaFK");

            migrationBuilder.CreateIndex(
                name: "IX_IK_KnjigaFK",
                table: "IK",
                column: "KnjigaFK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BibliotekaKnjiga");

            migrationBuilder.DropTable(
                name: "IK");

            migrationBuilder.DropTable(
                name: "B");

            migrationBuilder.DropTable(
                name: "K");
        }
    }
}
