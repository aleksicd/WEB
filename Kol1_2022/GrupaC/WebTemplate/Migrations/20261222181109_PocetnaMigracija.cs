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
                name: "Bolnica",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Lokacija = table.Column<string>(type: "TEXT", nullable: false),
                    BrOdeljenja = table.Column<int>(type: "INTEGER", nullable: false),
                    BrOsoblja = table.Column<int>(type: "INTEGER", nullable: false),
                    BrTelefona = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bolnica", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Lekar",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", nullable: false),
                    DatRodj = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DatDipl = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DatLic = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lekar", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Zaposlenje",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IDbroj = table.Column<int>(type: "INTEGER", nullable: false),
                    DatPotpisivanjaUgovora = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Specijalnost = table.Column<string>(type: "TEXT", nullable: false),
                    BolnicaFK = table.Column<int>(type: "INTEGER", nullable: true),
                    LekarFK = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zaposlenje", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Zaposlenje_Bolnica_BolnicaFK",
                        column: x => x.BolnicaFK,
                        principalTable: "Bolnica",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Zaposlenje_Lekar_LekarFK",
                        column: x => x.LekarFK,
                        principalTable: "Lekar",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Zaposlenje_BolnicaFK",
                table: "Zaposlenje",
                column: "BolnicaFK");

            migrationBuilder.CreateIndex(
                name: "IX_Zaposlenje_LekarFK",
                table: "Zaposlenje",
                column: "LekarFK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Zaposlenje");

            migrationBuilder.DropTable(
                name: "Bolnica");

            migrationBuilder.DropTable(
                name: "Lekar");
        }
    }
}
