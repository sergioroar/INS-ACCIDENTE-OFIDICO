using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INS.AccidenteOfidico.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class ContenidoPaginas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContenidoPagina",
                schema: "dbo",
                columns: table => new
                {
                    Clave = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContenidoPagina", x => x.Clave);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContenidoPagina",
                schema: "dbo");
        }
    }
}
