using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreDB_Schulnoten.Migrations
{
    /// <inheritdoc />
    public partial class Ersterstellung : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Fach",
                columns: table => new
                {
                    FachID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fachbezeichnung = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fach", x => x.FachID);
                });

            migrationBuilder.CreateTable(
                name: "Klasse",
                columns: table => new
                {
                    KlasseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Klassenname = table.Column<string>(type: "varchar(40)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klasse", x => x.KlasseID);
                });

            migrationBuilder.CreateTable(
                name: "Lehrer",
                columns: table => new
                {
                    PersonID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nachname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Vorname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Geburtsdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lehrer", x => x.PersonID);
                });

            migrationBuilder.CreateTable(
                name: "Notenschluessel",
                columns: table => new
                {
                    ProzentwertID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Note = table.Column<decimal>(type: "decimal(2,1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notenschluessel", x => x.ProzentwertID);
                });

            migrationBuilder.CreateTable(
                name: "Schueler",
                columns: table => new
                {
                    PersonID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nachname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Vorname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Geburtsdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KlasseID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schueler", x => x.PersonID);
                    table.ForeignKey(
                        name: "FK_Schueler_Klasse_KlasseID",
                        column: x => x.KlasseID,
                        principalTable: "Klasse",
                        principalColumn: "KlasseID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Leistungsbewertung",
                columns: table => new
                {
                    LeistungsbewertungID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Punkte = table.Column<int>(type: "int", nullable: false),
                    MaximalPunkte = table.Column<int>(type: "int", nullable: false),
                    Leistungsart = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Erfassungsdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProzentwertID = table.Column<int>(type: "int", nullable: false),
                    FachID = table.Column<int>(type: "int", nullable: false),
                    SchuelerID = table.Column<int>(type: "int", nullable: false),
                    LehrerID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leistungsbewertung", x => x.LeistungsbewertungID);
                    table.ForeignKey(
                        name: "FK_Leistungsbewertung_Fach_FachID",
                        column: x => x.FachID,
                        principalTable: "Fach",
                        principalColumn: "FachID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Leistungsbewertung_Lehrer_LehrerID",
                        column: x => x.LehrerID,
                        principalTable: "Lehrer",
                        principalColumn: "PersonID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Leistungsbewertung_Notenschluessel_ProzentwertID",
                        column: x => x.ProzentwertID,
                        principalTable: "Notenschluessel",
                        principalColumn: "ProzentwertID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Leistungsbewertung_Schueler_SchuelerID",
                        column: x => x.SchuelerID,
                        principalTable: "Schueler",
                        principalColumn: "PersonID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Leistungsbewertung_FachID",
                table: "Leistungsbewertung",
                column: "FachID");

            migrationBuilder.CreateIndex(
                name: "IX_Leistungsbewertung_LehrerID",
                table: "Leistungsbewertung",
                column: "LehrerID");

            migrationBuilder.CreateIndex(
                name: "IX_Leistungsbewertung_ProzentwertID",
                table: "Leistungsbewertung",
                column: "ProzentwertID");

            migrationBuilder.CreateIndex(
                name: "IX_Leistungsbewertung_SchuelerID",
                table: "Leistungsbewertung",
                column: "SchuelerID");

            migrationBuilder.CreateIndex(
                name: "IX_Schueler_KlasseID",
                table: "Schueler",
                column: "KlasseID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Leistungsbewertung");

            migrationBuilder.DropTable(
                name: "Fach");

            migrationBuilder.DropTable(
                name: "Lehrer");

            migrationBuilder.DropTable(
                name: "Notenschluessel");

            migrationBuilder.DropTable(
                name: "Schueler");

            migrationBuilder.DropTable(
                name: "Klasse");
        }
    }
}
