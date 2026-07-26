using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlamApp.Migrations
{
    /// <inheritdoc />
    public partial class CitaIdOpcionalEnVenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Citas_CitaId",
                table: "Ventas");

            migrationBuilder.AlterColumn<int>(
                name: "CitaId",
                table: "Ventas",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Citas_CitaId",
                table: "Ventas",
                column: "CitaId",
                principalTable: "Citas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Citas_CitaId",
                table: "Ventas");

            migrationBuilder.AlterColumn<int>(
                name: "CitaId",
                table: "Ventas",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Citas_CitaId",
                table: "Ventas",
                column: "CitaId",
                principalTable: "Citas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
