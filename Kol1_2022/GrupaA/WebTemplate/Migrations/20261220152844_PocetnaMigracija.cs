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
                name: "Aerodromi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Kod = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    Lokacija = table.Column<string>(type: "TEXT", nullable: false),
                    KapacitetLetelica = table.Column<int>(type: "INTEGER", nullable: false),
                    KapacitetPutnika = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aerodromi", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Letelice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    KapacitetPutnika = table.Column<int>(type: "INTEGER", nullable: false),
                    BrojOsoblja = table.Column<int>(type: "INTEGER", nullable: false),
                    BrojMotora = table.Column<int>(type: "INTEGER", nullable: false),
                    AerodromID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Letelice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Letelice_Aerodromi_AerodromID",
                        column: x => x.AerodromID,
                        principalTable: "Aerodromi",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Letovi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VremePoletanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VremeSletanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BrojPutnika = table.Column<int>(type: "INTEGER", nullable: false),
                    LetelicaFK = table.Column<int>(type: "INTEGER", nullable: true),
                    AerodromPolaskaFK = table.Column<int>(type: "INTEGER", nullable: true),
                    AerodromDolaskaFK = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Letovi", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Letovi_Aerodromi_AerodromDolaskaFK",
                        column: x => x.AerodromDolaskaFK,
                        principalTable: "Aerodromi",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Letovi_Aerodromi_AerodromPolaskaFK",
                        column: x => x.AerodromPolaskaFK,
                        principalTable: "Aerodromi",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Letovi_Letelice_LetelicaFK",
                        column: x => x.LetelicaFK,
                        principalTable: "Letelice",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Letelice_AerodromID",
                table: "Letelice",
                column: "AerodromID");

            migrationBuilder.CreateIndex(
                name: "IX_Letovi_AerodromDolaskaFK",
                table: "Letovi",
                column: "AerodromDolaskaFK");

            migrationBuilder.CreateIndex(
                name: "IX_Letovi_AerodromPolaskaFK",
                table: "Letovi",
                column: "AerodromPolaskaFK");

            migrationBuilder.CreateIndex(
                name: "IX_Letovi_LetelicaFK",
                table: "Letovi",
                column: "LetelicaFK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Letovi");

            migrationBuilder.DropTable(
                name: "Letelice");

            migrationBuilder.DropTable(
                name: "Aerodromi");
        }
    }
}
