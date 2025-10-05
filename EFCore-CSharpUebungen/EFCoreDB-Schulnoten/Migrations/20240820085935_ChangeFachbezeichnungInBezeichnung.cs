using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreDB_Schulnoten.Migrations
{
    /// <inheritdoc />
    public partial class ChangeFachbezeichnungInBezeichnung : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Fachbezeichnung",
                table: "Fach",
                newName: "Bezeichnung");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Bezeichnung",
                table: "Fach",
                newName: "Fachbezeichnung");
        }
    }
}
