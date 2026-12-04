using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INS.AccidenteOfidico.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Articulo",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Resumen = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    MinutosLectura = table.Column<int>(type: "int", nullable: false),
                    Destacado = table.Column<bool>(type: "bit", nullable: false),
                    Introduccion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false),
                    Secciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articulo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Aviso",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Nivel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Texto = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    CodigoDepartamento = table.Column<string>(type: "nchar(2)", fixedLength: true, maxLength: 2, nullable: true),
                    Publicado = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aviso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cuestionario",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cuestionario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DefinicionNivel",
                schema: "dbo",
                columns: table => new
                {
                    Grupo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nivel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefinicionNivel", x => new { x.Grupo, x.Nivel });
                });

            migrationBuilder.CreateTable(
                name: "Departamento",
                schema: "dbo",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "nchar(2)", fixedLength: true, maxLength: 2, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departamento", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "Especie",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Grupo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NombresComunes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreCientifico = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Nivel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EtiquetaNivel = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    DescripcionRiesgo = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    TipoVeneno = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DescripcionVeneno = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    TamanoPromedio = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Actividad = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DescripcionActividad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Sintomas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Identificacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Habitat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comportamiento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Alimentacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AntivenenoRecomendado = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    PasosSiLaEncuentra = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especie", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreguntaFrecuente",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Categoria = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Pregunta = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Respuesta = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreguntaFrecuente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TerminoGlosario",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Termino = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Definicion = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerminoGlosario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreguntaCuestionario",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCuestionario = table.Column<int>(type: "int", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Enunciado = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Opciones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correcta = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    Explicacion = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreguntaCuestionario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreguntaCuestionario_Cuestionario_IdCuestionario",
                        column: x => x.IdCuestionario,
                        principalSchema: "dbo",
                        principalTable: "Cuestionario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Municipio",
                schema: "dbo",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "nchar(5)", fixedLength: true, maxLength: 5, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CodigoDepartamento = table.Column<string>(type: "nchar(2)", fixedLength: true, maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipio", x => x.Codigo);
                    table.ForeignKey(
                        name: "FK_Municipio_Departamento_CodigoDepartamento",
                        column: x => x.CodigoDepartamento,
                        principalSchema: "dbo",
                        principalTable: "Departamento",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EspecieDepartamento",
                schema: "dbo",
                columns: table => new
                {
                    IdEspecie = table.Column<int>(type: "int", nullable: false),
                    CodigoDepartamento = table.Column<string>(type: "nchar(2)", fixedLength: true, maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EspecieDepartamento", x => new { x.IdEspecie, x.CodigoDepartamento });
                    table.ForeignKey(
                        name: "FK_EspecieDepartamento_Departamento_CodigoDepartamento",
                        column: x => x.CodigoDepartamento,
                        principalSchema: "dbo",
                        principalTable: "Departamento",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EspecieDepartamento_Especie_IdEspecie",
                        column: x => x.IdEspecie,
                        principalSchema: "dbo",
                        principalTable: "Especie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Hospital",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoREPS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CodigoMunicipio = table.Column<string>(type: "nchar(5)", fixedLength: true, maxLength: 5, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Horario = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    NivelAtencion = table.Column<int>(type: "int", nullable: false),
                    Latitud = table.Column<double>(type: "float", nullable: true),
                    Longitud = table.Column<double>(type: "float", nullable: true),
                    PendienteValidacion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hospital", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hospital_Municipio_CodigoMunicipio",
                        column: x => x.CodigoMunicipio,
                        principalSchema: "dbo",
                        principalTable: "Municipio",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalAntiveneno",
                schema: "dbo",
                columns: table => new
                {
                    IdHospital = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalAntiveneno", x => new { x.IdHospital, x.Tipo });
                    table.ForeignKey(
                        name: "FK_HospitalAntiveneno_Hospital_IdHospital",
                        column: x => x.IdHospital,
                        principalSchema: "dbo",
                        principalTable: "Hospital",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articulo_Slug",
                schema: "dbo",
                table: "Articulo",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Especie_Slug",
                schema: "dbo",
                table: "Especie",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EspecieDepartamento_CodigoDepartamento",
                schema: "dbo",
                table: "EspecieDepartamento",
                column: "CodigoDepartamento");

            migrationBuilder.CreateIndex(
                name: "IX_Hospital_CodigoMunicipio",
                schema: "dbo",
                table: "Hospital",
                column: "CodigoMunicipio");

            migrationBuilder.CreateIndex(
                name: "IX_Municipio_CodigoDepartamento",
                schema: "dbo",
                table: "Municipio",
                column: "CodigoDepartamento");

            migrationBuilder.CreateIndex(
                name: "IX_PreguntaCuestionario_IdCuestionario",
                schema: "dbo",
                table: "PreguntaCuestionario",
                column: "IdCuestionario");

            migrationBuilder.CreateIndex(
                name: "IX_TerminoGlosario_Termino",
                schema: "dbo",
                table: "TerminoGlosario",
                column: "Termino",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Articulo",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Aviso",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "DefinicionNivel",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EspecieDepartamento",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "HospitalAntiveneno",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PreguntaCuestionario",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PreguntaFrecuente",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TerminoGlosario",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Especie",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Hospital",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Cuestionario",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Municipio",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Departamento",
                schema: "dbo");
        }
    }
}
