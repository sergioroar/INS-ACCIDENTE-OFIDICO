using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INS.AccidenteOfidico.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class AvisosVigencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Fuente",
                schema: "dbo",
                table: "Aviso",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "VigenteHasta",
                schema: "dbo",
                table: "Aviso",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Aviso_Publicado_VigenteHasta",
                schema: "dbo",
                table: "Aviso",
                columns: new[] { "Publicado", "VigenteHasta" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Aviso_Publicado_VigenteHasta",
                schema: "dbo",
                table: "Aviso");

            migrationBuilder.DropColumn(
                name: "Fuente",
                schema: "dbo",
                table: "Aviso");

            migrationBuilder.DropColumn(
                name: "VigenteHasta",
                schema: "dbo",
                table: "Aviso");
        }
    }
}
