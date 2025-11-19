using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Compania", "Descripcion", "Imagen", "Nombre", "Precio", "RestriccionEdad" },
                values: new object[,]
                {
                    { 3, "DemoCorp", "Descripción de ejemplo", null, "Producto Demo 1", 100m, 18 },
                    { 4, "TestCorp", "Otro producto de prueba", null, "Producto Demo 2", 250m, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Compania", "Descripcion", "Imagen", "Nombre", "Precio", "RestriccionEdad" },
                values: new object[,]
                {
                    { 1, "DemoCorp", "Descripción de ejemplo", null, "Producto Demo 1", 100m, 18 },
                    { 2, "TestCorp", "Otro producto de prueba", null, "Producto Demo 2", 250m, null }
                });
        }
    }
}
