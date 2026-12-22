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
                name: "Elektrodistribucija",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Grad = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    BrRadnika = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Elektrodistribucija", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Potrosac",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", nullable: false),
                    Godina = table.Column<int>(type: "INTEGER", nullable: false),
                    MestoRodjenja = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Potrosac", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ElektrodistribucijaID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DP", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DP_Elektrodistribucija_ElektrodistribucijaID",
                        column: x => x.ElektrodistribucijaID,
                        principalTable: "Elektrodistribucija",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PnP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KorisnickiBr = table.Column<int>(type: "INTEGER", nullable: false),
                    PotpisanUgovor = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BrBrojila = table.Column<int>(type: "INTEGER", nullable: false),
                    DistributivnoPodrucjeFK = table.Column<int>(type: "INTEGER", nullable: true),
                    PotrosacFK = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PnP", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PnP_DP_DistributivnoPodrucjeFK",
                        column: x => x.DistributivnoPodrucjeFK,
                        principalTable: "DP",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PnP_Potrosac_PotrosacFK",
                        column: x => x.PotrosacFK,
                        principalTable: "Potrosac",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DP_ElektrodistribucijaID",
                table: "DP",
                column: "ElektrodistribucijaID");

            migrationBuilder.CreateIndex(
                name: "IX_PnP_DistributivnoPodrucjeFK",
                table: "PnP",
                column: "DistributivnoPodrucjeFK");

            migrationBuilder.CreateIndex(
                name: "IX_PnP_PotrosacFK",
                table: "PnP",
                column: "PotrosacFK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PnP");

            migrationBuilder.DropTable(
                name: "DP");

            migrationBuilder.DropTable(
                name: "Potrosac");

            migrationBuilder.DropTable(
                name: "Elektrodistribucija");
        }
    }
}
