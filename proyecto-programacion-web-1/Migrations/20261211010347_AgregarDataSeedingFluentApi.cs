using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace proyecto_programacion_web_1.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDataSeedingFluentApi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Activo", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Desarrollo de software, soporte técnico, redes y análisis de datos.", "Tecnología y Sistemas" },
                    { 2, true, "Contabilidad, administración de empresas, caja y auditoría.", "Administración y Finanzas" },
                    { 3, true, "Atención al cliente, ejecutivos comerciales y marketing digital.", "Ventas y Marketing" },
                    { 4, true, "Almacenes, distribución, compras e inventario.", "Logística y Operaciones" },
                    { 5, true, "Hotelería, restaurantes, vitivinicultura y atención turística regional.", "Gastronomía y Turismo" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Audita empresas, categorías, usuarios y métricas globales.", "Administrador" },
                    { 2, "Publica vacantes laborales, gestiona postulantes y exporta reportes.", "Reclutador" },
                    { 3, "Administra su perfil, hoja de vida en PDF y postulaciones.", "Postulante" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
