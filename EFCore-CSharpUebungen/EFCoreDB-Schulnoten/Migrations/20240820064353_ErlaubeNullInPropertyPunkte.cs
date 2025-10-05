using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreDB_Schulnoten.Migrations
{
    /// <inheritdoc />
    public partial class ErlaubeNullInPropertyPunkte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Punkte",
                table: "Leistungsbewertung",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Punkte",
                table: "Leistungsbewertung",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
