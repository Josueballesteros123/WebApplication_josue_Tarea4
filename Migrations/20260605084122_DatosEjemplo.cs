using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication_josue_Tarea4.Migrations
{
    /// <inheritdoc />
    public partial class DatosEjemplo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Activa", "Descripcion", "FechaCreacion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Refrescos, jugos y bebidas calientes", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bebidas" },
                    { 2, true, "Carnes, pastas y platos principales", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Platos Fuertes" },
                    { 3, true, "Dulces, helados y pasteles", new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Postres" },
                    { 4, true, "Sopas, ensaladas y aperitivos", new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Entradas" }
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Direccion", "Email", "NombreCompleto", "Telefono" },
                values: new object[,]
                {
                    { 1, "Av. Principal 123", "josue@email.com", "Josue Martinez", "0991234567" },
                    { 2, "Calle Secundaria 456", "maria@email.com", "Maria Lopez", "0987654321" },
                    { 3, "Av. Central 789", "carlos@email.com", "Carlos Perez", "0976543210" }
                });

            migrationBuilder.InsertData(
                table: "Pedidos",
                columns: new[] { "Id", "ClienteId", "Estado", "Fecha", "Total" },
                values: new object[,]
                {
                    { 1, 1, "Entregado", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 20.00m },
                    { 2, 2, "Pendiente", new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 15.50m },
                    { 3, 3, "En Preparacion", new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 25.00m }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "CategoriaId", "Disponible", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, 1, true, "Coca Cola", 1.50m },
                    { 2, 1, true, "Jugo de Naranja", 2.00m },
                    { 3, 2, true, "Hamburguesa Clasica", 8.50m },
                    { 4, 2, true, "Pasta Alfredo", 7.00m },
                    { 5, 2, true, "Lomo Saltado", 12.00m },
                    { 6, 3, true, "Flan de Vainilla", 3.50m },
                    { 7, 3, true, "Brownie con Helado", 4.50m },
                    { 8, 4, true, "Sopa del Dia", 3.00m }
                });

            migrationBuilder.InsertData(
                table: "DetallePedidos",
                columns: new[] { "Id", "Cantidad", "PedidoId", "ProductoId", "Subtotal" },
                values: new object[,]
                {
                    { 1, 2, 1, 3, 17.00m },
                    { 2, 2, 1, 1, 3.00m },
                    { 3, 1, 2, 4, 7.00m },
                    { 4, 1, 2, 3, 8.50m },
                    { 5, 1, 3, 5, 12.00m },
                    { 6, 2, 3, 7, 9.00m },
                    { 7, 1, 3, 2, 4.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DetallePedidos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DetallePedidos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DetallePedidos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DetallePedidos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DetallePedidos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DetallePedidos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DetallePedidos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pedidos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pedidos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pedidos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
