using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlamApp.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPaypalATransacciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GatewayResponse",
                table: "Pagos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayPalApprovalUrl",
                table: "Pagos",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayPalCaptureId",
                table: "Pagos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayPalOrderId",
                table: "Pagos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GatewayResponse",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "PayPalApprovalUrl",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "PayPalCaptureId",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "PayPalOrderId",
                table: "Pagos");
        }
    }
}
