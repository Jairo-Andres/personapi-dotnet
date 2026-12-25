using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace personapi_dotnet.Migrations
{
    /// <inheritdoc />
    public partial class BorradoEnCascadaDeEstudios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_estudio_profesion",
                table: "estudios");

            migrationBuilder.AddForeignKey(
                name: "FK_estudio_profesion",
                table: "estudios",
                column: "id_prof",
                principalTable: "profesion",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_estudio_profesion",
                table: "estudios");

            migrationBuilder.AddForeignKey(
                name: "FK_estudio_profesion",
                table: "estudios",
                column: "id_prof",
                principalTable: "profesion",
                principalColumn: "id");
        }
    }
}
