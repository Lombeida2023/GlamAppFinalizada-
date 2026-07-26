using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlamApp.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPayphoneATransacciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PayphonePaymentUrl",
                table: "Pagos",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayphonePaymentUrl",
                table: "Pagos");
        }
    }
}
