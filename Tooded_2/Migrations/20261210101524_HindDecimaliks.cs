using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tooded_2.Migrations;

public partial class HindDecimaliks : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Uued hinnad säilitatakse senditäpselt; varasema real-tüübi kadunud täpsust ei saa taastada.
        migrationBuilder.AlterColumn<decimal>(
            name: "Hind", table: "Toodetabel", type: "decimal(18,2)", nullable: false,
            oldClrType: typeof(float), oldType: "real");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<float>(
            name: "Hind", table: "Toodetabel", type: "real", nullable: false,
            oldClrType: typeof(decimal), oldType: "decimal(18,2)");
    }
}
