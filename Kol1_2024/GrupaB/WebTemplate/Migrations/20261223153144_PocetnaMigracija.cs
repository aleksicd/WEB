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
                name: "M",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Sifra = table.Column<int>(type: "INTEGER", nullable: false),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Cena = table.Column<double>(type: "REAL", nullable: false),
                    Proizvodjac = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_M", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "S",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Adresa = table.Column<string>(type: "TEXT", nullable: false),
                    BrTel = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_S", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "IM",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kolicina = table.Column<int>(type: "INTEGER", nullable: false),
                    DatIsporuke = table.Column<DateTime>(type: "TEXT", nullable: false),
                    StovaristeFK = table.Column<int>(type: "INTEGER", nullable: true),
                    MaterijalFK = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IM", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IM_M_MaterijalFK",
                        column: x => x.MaterijalFK,
                        principalTable: "M",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_IM_S_StovaristeFK",
                        column: x => x.StovaristeFK,
                        principalTable: "S",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MaterijalStovariste",
                columns: table => new
                {
                    MaterijaliID = table.Column<int>(type: "INTEGER", nullable: false),
                    SID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterijalStovariste", x => new { x.MaterijaliID, x.SID });
                    table.ForeignKey(
                        name: "FK_MaterijalStovariste_M_MaterijaliID",
                        column: x => x.MaterijaliID,
                        principalTable: "M",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterijalStovariste_S_SID",
                        column: x => x.SID,
                        principalTable: "S",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IM_MaterijalFK",
                table: "IM",
                column: "MaterijalFK");

            migrationBuilder.CreateIndex(
                name: "IX_IM_StovaristeFK",
                table: "IM",
                column: "StovaristeFK");

            migrationBuilder.CreateIndex(
                name: "IX_MaterijalStovariste_SID",
                table: "MaterijalStovariste",
                column: "SID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IM");

            migrationBuilder.DropTable(
                name: "MaterijalStovariste");

            migrationBuilder.DropTable(
                name: "M");

            migrationBuilder.DropTable(
                name: "S");
        }
    }
}
