using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreLagerverwaltung.Migrations
{
    /// <inheritdoc />
    public partial class Ersterstellung : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kisten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Breite = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    Laenge = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    Hoehe = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    Volumen = table.Column<decimal>(type: "decimal(6,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kisten", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kisten");
        }
    }
}
