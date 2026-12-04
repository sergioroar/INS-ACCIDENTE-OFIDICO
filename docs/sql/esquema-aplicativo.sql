IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[Articulo] (
        [Id] int NOT NULL IDENTITY,
        [Slug] nvarchar(80) NOT NULL,
        [Titulo] nvarchar(200) NOT NULL,
        [Resumen] nvarchar(400) NOT NULL,
        [Categoria] nvarchar(40) NOT NULL,
        [MinutosLectura] int NOT NULL,
        [Destacado] bit NOT NULL,
        [Introduccion] nvarchar(max) NOT NULL,
        [PendienteValidacion] bit NOT NULL,
        [Secciones] nvarchar(max) NULL,
        CONSTRAINT [PK_Articulo] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[Aviso] (
        [Id] int NOT NULL IDENTITY,
        [Titulo] nvarchar(120) NOT NULL,
        [Nivel] nvarchar(20) NOT NULL,
        [Texto] nvarchar(600) NOT NULL,
        [CodigoDepartamento] nchar(2) NULL,
        [Publicado] datetimeoffset NOT NULL,
        [PendienteValidacion] bit NOT NULL,
        CONSTRAINT [PK_Aviso] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[Cuestionario] (
        [Id] int NOT NULL IDENTITY,
        [Titulo] nvarchar(120) NOT NULL,
        [Descripcion] nvarchar(300) NOT NULL,
        [PendienteValidacion] bit NOT NULL,
        CONSTRAINT [PK_Cuestionario] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[DefinicionNivel] (
        [Grupo] nvarchar(20) NOT NULL,
        [Nivel] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_DefinicionNivel] PRIMARY KEY ([Grupo], [Nivel])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[Departamento] (
        [Codigo] nchar(2) NOT NULL,
        [Nombre] nvarchar(80) NOT NULL,
        CONSTRAINT [PK_Departamento] PRIMARY KEY ([Codigo])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[Especie] (
        [Id] int NOT NULL IDENTITY,
        [Slug] nvarchar(80) NOT NULL,
        [Grupo] nvarchar(20) NOT NULL,
        [NombresComunes] nvarchar(max) NOT NULL,
        [NombreCientifico] nvarchar(120) NOT NULL,
        [Nivel] nvarchar(20) NOT NULL,
        [EtiquetaNivel] nvarchar(80) NOT NULL,
        [DescripcionRiesgo] nvarchar(400) NOT NULL,
        [TipoVeneno] nvarchar(40) NULL,
        [DescripcionVeneno] nvarchar(400) NULL,
        [TamanoPromedio] nvarchar(40) NULL,
        [Actividad] nvarchar(40) NULL,
        [DescripcionActividad] nvarchar(200) NULL,
        [Sintomas] nvarchar(max) NOT NULL,
        [Identificacion] nvarchar(max) NULL,
        [Habitat] nvarchar(max) NULL,
        [Comportamiento] nvarchar(max) NULL,
        [Alimentacion] nvarchar(max) NULL,
        [AntivenenoRecomendado] nvarchar(120) NULL,
        [PasosSiLaEncuentra] nvarchar(max) NOT NULL,
        [Imagen] nvarchar(260) NULL,
        [PendienteValidacion] bit NOT NULL,
        CONSTRAINT [PK_Especie] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[PreguntaFrecuente] (
        [Id] int NOT NULL IDENTITY,
        [Categoria] nvarchar(20) NOT NULL,
        [Orden] int NOT NULL,
        [Pregunta] nvarchar(300) NOT NULL,
        [Respuesta] nvarchar(1000) NOT NULL,
        [PendienteValidacion] bit NOT NULL,
        CONSTRAINT [PK_PreguntaFrecuente] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[TerminoGlosario] (
        [Id] int NOT NULL IDENTITY,
        [Termino] nvarchar(80) NOT NULL,
        [Categoria] nvarchar(40) NOT NULL,
        [Definicion] nvarchar(600) NOT NULL,
        [PendienteValidacion] bit NOT NULL,
        CONSTRAINT [PK_TerminoGlosario] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[PreguntaCuestionario] (
        [Id] int NOT NULL IDENTITY,
        [IdCuestionario] int NOT NULL,
        [Orden] int NOT NULL,
        [Enunciado] nvarchar(300) NOT NULL,
        [Opciones] nvarchar(max) NOT NULL,
        [Correcta] nvarchar(1) NOT NULL,
        [Explicacion] nvarchar(600) NOT NULL,
        CONSTRAINT [PK_PreguntaCuestionario] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PreguntaCuestionario_Cuestionario_IdCuestionario] FOREIGN KEY ([IdCuestionario]) REFERENCES [dbo].[Cuestionario] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[Municipio] (
        [Codigo] nchar(5) NOT NULL,
        [Nombre] nvarchar(80) NOT NULL,
        [CodigoDepartamento] nchar(2) NOT NULL,
        CONSTRAINT [PK_Municipio] PRIMARY KEY ([Codigo]),
        CONSTRAINT [FK_Municipio_Departamento_CodigoDepartamento] FOREIGN KEY ([CodigoDepartamento]) REFERENCES [dbo].[Departamento] ([Codigo]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[EspecieDepartamento] (
        [IdEspecie] int NOT NULL,
        [CodigoDepartamento] nchar(2) NOT NULL,
        CONSTRAINT [PK_EspecieDepartamento] PRIMARY KEY ([IdEspecie], [CodigoDepartamento]),
        CONSTRAINT [FK_EspecieDepartamento_Departamento_CodigoDepartamento] FOREIGN KEY ([CodigoDepartamento]) REFERENCES [dbo].[Departamento] ([Codigo]) ON DELETE CASCADE,
        CONSTRAINT [FK_EspecieDepartamento_Especie_IdEspecie] FOREIGN KEY ([IdEspecie]) REFERENCES [dbo].[Especie] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[Hospital] (
        [Id] int NOT NULL IDENTITY,
        [CodigoREPS] nvarchar(20) NULL,
        [Nombre] nvarchar(200) NOT NULL,
        [CodigoMunicipio] nchar(5) NOT NULL,
        [Direccion] nvarchar(200) NOT NULL,
        [Telefono] nvarchar(30) NULL,
        [Horario] nvarchar(80) NOT NULL,
        [NivelAtencion] int NOT NULL,
        [Latitud] float NULL,
        [Longitud] float NULL,
        [PendienteValidacion] bit NOT NULL,
        CONSTRAINT [PK_Hospital] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Hospital_Municipio_CodigoMunicipio] FOREIGN KEY ([CodigoMunicipio]) REFERENCES [dbo].[Municipio] ([Codigo]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE TABLE [dbo].[HospitalAntiveneno] (
        [IdHospital] int NOT NULL,
        [Tipo] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_HospitalAntiveneno] PRIMARY KEY ([IdHospital], [Tipo]),
        CONSTRAINT [FK_HospitalAntiveneno_Hospital_IdHospital] FOREIGN KEY ([IdHospital]) REFERENCES [dbo].[Hospital] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Articulo_Slug] ON [dbo].[Articulo] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Especie_Slug] ON [dbo].[Especie] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE INDEX [IX_EspecieDepartamento_CodigoDepartamento] ON [dbo].[EspecieDepartamento] ([CodigoDepartamento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE INDEX [IX_Hospital_CodigoMunicipio] ON [dbo].[Hospital] ([CodigoMunicipio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE INDEX [IX_Municipio_CodigoDepartamento] ON [dbo].[Municipio] ([CodigoDepartamento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE INDEX [IX_PreguntaCuestionario_IdCuestionario] ON [dbo].[PreguntaCuestionario] ([IdCuestionario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TerminoGlosario_Termino] ON [dbo].[TerminoGlosario] ([Termino]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204014626_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204014626_Inicial', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204132849_ContenidoPaginas'
)
BEGIN
    CREATE TABLE [dbo].[ContenidoPagina] (
        [Clave] nvarchar(40) NOT NULL,
        [Json] nvarchar(max) NOT NULL,
        [PendienteValidacion] bit NOT NULL,
        CONSTRAINT [PK_ContenidoPagina] PRIMARY KEY ([Clave])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204132849_ContenidoPaginas'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204132849_ContenidoPaginas', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204135446_AvisosVigencia'
)
BEGIN
    ALTER TABLE [dbo].[Aviso] ADD [Fuente] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204135446_AvisosVigencia'
)
BEGIN
    ALTER TABLE [dbo].[Aviso] ADD [VigenteHasta] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204135446_AvisosVigencia'
)
BEGIN
    CREATE INDEX [IX_Aviso_Publicado_VigenteHasta] ON [dbo].[Aviso] ([Publicado], [VigenteHasta]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204135446_AvisosVigencia'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204135446_AvisosVigencia', N'10.0.15');
END;

COMMIT;
GO

