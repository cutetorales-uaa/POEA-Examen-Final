USE master;
GO
IF DB_ID(N'ReclamosPOEA') IS NULL
    EXEC(N'CREATE DATABASE ReclamosPOEA');
GO
USE ReclamosPOEA;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.CategoriasReclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CategoriasReclamos (
        CategoriaID INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(100) NOT NULL,
        Estado BIT NOT NULL
    );
    INSERT INTO dbo.CategoriasReclamos (Nombre, Descripcion, Estado) VALUES
    (N'Servicio', N'Acceso y disponibilidad', 1),
    (N'Facturación', N'Cobros y comprobantes', 1),
    (N'Atención', N'Atención al usuario', 1),
    (N'Archivo', N'Categoría inactiva para pruebas', 0);
END;
IF OBJECT_ID(N'dbo.EstadosReclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EstadosReclamos (
        EstadoID INT IDENTITY(1,1) PRIMARY KEY,
        Descripcion NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.EstadosReclamos (Descripcion) VALUES
    (N'Pendiente'), (N'En proceso'), (N'Resuelto'), (N'Cerrado');
END;
IF OBJECT_ID(N'dbo.Reclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reclamos (
        ReclamoID INT IDENTITY(1,1) PRIMARY KEY,
        NumeroReclamo NVARCHAR(30) NOT NULL CONSTRAINT UQ_NumeroReclamo UNIQUE,
        NombreSolicitante NVARCHAR(150) NOT NULL,
        Documento NVARCHAR(30) NOT NULL,
        Asunto NVARCHAR(150) NOT NULL,
        CategoriaID INT NOT NULL REFERENCES dbo.CategoriasReclamos(CategoriaID),
        Descripcion NVARCHAR(MAX) NOT NULL,
        EstadoID INT NOT NULL REFERENCES dbo.EstadosReclamos(EstadoID),
        FechaRegistro DATETIME NOT NULL
    );
END;
COMMIT;
GO
