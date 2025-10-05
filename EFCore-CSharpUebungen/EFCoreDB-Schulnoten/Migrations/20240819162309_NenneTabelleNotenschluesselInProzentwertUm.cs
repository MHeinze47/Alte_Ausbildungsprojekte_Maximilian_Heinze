using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreDB_Schulnoten.Migrations
{
    /// <inheritdoc />
    public partial class NenneTabelleNotenschluesselInProzentwertUm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leistungsbewertung_Notenschluessel_ProzentwertID",
                table: "Leistungsbewertung");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Notenschluessel",
                table: "Notenschluessel");

            migrationBuilder.RenameTable(
                name: "Notenschluessel",
                newName: "Prozentwert");

            migrationBuilder.AlterColumn<decimal>(
                name: "Note",
                table: "Prozentwert",
                type: "decimal(1,1)",
                precision: 1,
                scale: 1,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(2,1)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Prozentwert",
                table: "Prozentwert",
                column: "ProzentwertID");

            migrationBuilder.AddForeignKey(
                name: "FK_Leistungsbewertung_Prozentwert_ProzentwertID",
                table: "Leistungsbewertung",
                column: "ProzentwertID",
                principalTable: "Prozentwert",
                principalColumn: "ProzentwertID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leistungsbewertung_Prozentwert_ProzentwertID",
                table: "Leistungsbewertung");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Prozentwert",
                table: "Prozentwert");

            migrationBuilder.RenameTable(
                name: "Prozentwert",
                newName: "Notenschluessel");

            migrationBuilder.AlterColumn<decimal>(
                name: "Note",
                table: "Notenschluessel",
                type: "decimal(2,1)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(1,1)",
                oldPrecision: 1,
                oldScale: 1);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Notenschluessel",
                table: "Notenschluessel",
                column: "ProzentwertID");

            migrationBuilder.AddForeignKey(
                name: "FK_Leistungsbewertung_Notenschluessel_ProzentwertID",
                table: "Leistungsbewertung",
                column: "ProzentwertID",
                principalTable: "Notenschluessel",
                principalColumn: "ProzentwertID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
