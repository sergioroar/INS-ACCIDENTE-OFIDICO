using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INS.AccidenteOfidico.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class CreditoImagen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreditoImagen",
                schema: "dbo",
                table: "Especie",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreditoImagen",
                schema: "dbo",
                table: "Especie");
        }
    }
}
