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

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[AspNetRoles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[AspNetUsers] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[ConsentimientoDatos] (
        [Id] int NOT NULL IDENTITY,
        [IdUsuario] int NOT NULL,
        [VersionPolitica] nvarchar(10) NOT NULL,
        [FechaAceptacion] datetimeoffset NOT NULL,
        [Ip] nvarchar(45) NOT NULL,
        CONSTRAINT [PK_ConsentimientoDatos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ConsentimientoDatos_AspNetUsers_IdUsuario] FOREIGN KEY ([IdUsuario]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[Reporte] (
        [Id] int NOT NULL IDENTITY,
        [IdCliente] uniqueidentifier NOT NULL,
        [TipoAnimal] nvarchar(20) NOT NULL,
        [FechaIncidente] date NOT NULL,
        [HoraIncidente] time NULL,
        [CodigoDepartamento] nchar(2) NOT NULL,
        [CodigoMunicipio] nchar(5) NOT NULL,
        [AreaOcurrencia] nvarchar(20) NULL,
        [Gravedad] nvarchar(20) NOT NULL,
        [Latitud] float NULL,
        [Longitud] float NULL,
        [EdadPaciente] int NULL,
        [Genero] nvarchar(20) NULL,
        [ParteCuerpo] nvarchar(20) NULL,
        [IdHospital] int NULL,
        [HospitalOtro] nvarchar(200) NULL,
        [Descripcion] nvarchar(1000) NULL,
        [Estado] nvarchar(20) NOT NULL,
        [IdReportante] int NOT NULL,
        [FechaRecepcion] datetimeoffset NOT NULL,
        CONSTRAINT [PK_Reporte] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reporte_AspNetUsers_IdReportante] FOREIGN KEY ([IdReportante]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reporte_Departamento_CodigoDepartamento] FOREIGN KEY ([CodigoDepartamento]) REFERENCES [dbo].[Departamento] ([Codigo]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reporte_Hospital_IdHospital] FOREIGN KEY ([IdHospital]) REFERENCES [dbo].[Hospital] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reporte_Municipio_CodigoMunicipio] FOREIGN KEY ([CodigoMunicipio]) REFERENCES [dbo].[Municipio] ([Codigo]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[ReporteArana] (
        [IdReporte] int NOT NULL,
        [Color] nvarchar(100) NULL,
        [Tamano] nvarchar(20) NULL,
        [Marcas] nvarchar(100) NULL,
        [TipoTela] nvarchar(20) NULL,
        [EspecieDeclarada] nvarchar(100) NULL,
        CONSTRAINT [PK_ReporteArana] PRIMARY KEY ([IdReporte]),
        CONSTRAINT [FK_ReporteArana_Reporte_IdReporte] FOREIGN KEY ([IdReporte]) REFERENCES [dbo].[Reporte] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[ReporteEscorpion] (
        [IdReporte] int NOT NULL,
        [ColorGeneral] nvarchar(100) NULL,
        [ColorCola] nvarchar(100) NULL,
        [ColorAguijon] nvarchar(100) NULL,
        [Tamano] nvarchar(20) NULL,
        [TenazasGrandes] bit NULL,
        CONSTRAINT [PK_ReporteEscorpion] PRIMARY KEY ([IdReporte]),
        CONSTRAINT [FK_ReporteEscorpion_Reporte_IdReporte] FOREIGN KEY ([IdReporte]) REFERENCES [dbo].[Reporte] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[ReporteOtro] (
        [IdReporte] int NOT NULL,
        [DescripcionAnimal] nvarchar(200) NULL,
        [Color] nvarchar(100) NULL,
        [Tamano] nvarchar(100) NULL,
        CONSTRAINT [PK_ReporteOtro] PRIMARY KEY ([IdReporte]),
        CONSTRAINT [FK_ReporteOtro_Reporte_IdReporte] FOREIGN KEY ([IdReporte]) REFERENCES [dbo].[Reporte] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE TABLE [dbo].[ReporteSerpiente] (
        [IdReporte] int NOT NULL,
        [ColorPatron] nvarchar(100) NULL,
        [Tamano] nvarchar(20) NULL,
        [EspecieDeclarada] nvarchar(100) NULL,
        [GrupoDeclarado] nvarchar(20) NULL,
        CONSTRAINT [PK_ReporteSerpiente] PRIMARY KEY ([IdReporte]),
        CONSTRAINT [FK_ReporteSerpiente_Reporte_IdReporte] FOREIGN KEY ([IdReporte]) REFERENCES [dbo].[Reporte] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [dbo].[AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [dbo].[AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_ConsentimientoDatos_IdUsuario] ON [dbo].[ConsentimientoDatos] ([IdUsuario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_Reporte_CodigoDepartamento] ON [dbo].[Reporte] ([CodigoDepartamento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_Reporte_CodigoMunicipio] ON [dbo].[Reporte] ([CodigoMunicipio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Reporte_IdCliente] ON [dbo].[Reporte] ([IdCliente]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_Reporte_IdHospital] ON [dbo].[Reporte] ([IdHospital]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    CREATE INDEX [IX_Reporte_IdReportante] ON [dbo].[Reporte] ([IdReportante]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208185052_CuentasYReportes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261208185052_CuentasYReportes', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209023004_CreditoImagen'
)
BEGIN
    ALTER TABLE [dbo].[Especie] ADD [CreditoImagen] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209023004_CreditoImagen'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209023004_CreditoImagen', N'10.0.15');
END;

COMMIT;
GO

