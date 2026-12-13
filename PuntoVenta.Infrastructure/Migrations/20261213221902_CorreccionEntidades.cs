using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PuntoVenta.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CorreccionEntidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_clienteId",
                table: "Ventas");

            migrationBuilder.RenameColumn(
                name: "clienteId",
                table: "Ventas",
                newName: "ClienteId");

            migrationBuilder.RenameIndex(
                name: "IX_Ventas_clienteId",
                table: "Ventas",
                newName: "IX_Ventas_ClienteId");

            migrationBuilder.RenameColumn(
                name: "stock",
                table: "Productos",
                newName: "Stock");

            migrationBuilder.RenameColumn(
                name: "correo",
                table: "Clientes",
                newName: "Correo");

            migrationBuilder.RenameColumn(
                name: "cedulaRnc",
                table: "Clientes",
                newName: "CedulaRnc");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "Lácteos");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "Panadería");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas");

            migrationBuilder.RenameColumn(
                name: "ClienteId",
                table: "Ventas",
                newName: "clienteId");

            migrationBuilder.RenameIndex(
                name: "IX_Ventas_ClienteId",
                table: "Ventas",
                newName: "IX_Ventas_clienteId");

            migrationBuilder.RenameColumn(
                name: "Stock",
                table: "Productos",
                newName: "stock");

            migrationBuilder.RenameColumn(
                name: "Correo",
                table: "Clientes",
                newName: "correo");

            migrationBuilder.RenameColumn(
                name: "CedulaRnc",
                table: "Clientes",
                newName: "cedulaRnc");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "Lacteos");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "Panaderia");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_clienteId",
                table: "Ventas",
                column: "clienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
