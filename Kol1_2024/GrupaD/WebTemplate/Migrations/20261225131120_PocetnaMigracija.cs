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
                name: "A",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    ImeProizvodjaca = table.Column<string>(type: "TEXT", nullable: false),
                    DatumIzdavanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MesecnaPretplata = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_A", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "K",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", nullable: false),
                    JMBG = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Sifra = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_K", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "P",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KljucPretplate = table.Column<string>(type: "TEXT", nullable: false),
                    DatumPretplate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BrojMeseci = table.Column<int>(type: "INTEGER", nullable: false),
                    KorisnikFK = table.Column<int>(type: "INTEGER", nullable: true),
                    AplikacijaFK = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_P", x => x.ID);
                    table.ForeignKey(
                        name: "FK_P_A_AplikacijaFK",
                        column: x => x.AplikacijaFK,
                        principalTable: "A",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_P_K_KorisnikFK",
                        column: x => x.KorisnikFK,
                        principalTable: "K",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_P_AplikacijaFK",
                table: "P",
                column: "AplikacijaFK");

            migrationBuilder.CreateIndex(
                name: "IX_P_KorisnikFK",
                table: "P",
                column: "KorisnikFK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "P");

            migrationBuilder.DropTable(
                name: "A");

            migrationBuilder.DropTable(
                name: "K");
        }
    }
}
