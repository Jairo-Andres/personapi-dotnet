using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace personapi_dotnet.Migrations
{
    /// <inheritdoc />
    public partial class HistorialDeCambios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cambio",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    usuario = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    accion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    entidad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    clave = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    campos = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cambio", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cambio_entidad_clave",
                table: "cambio",
                columns: new[] { "entidad", "clave" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cambio");
        }
    }
}
