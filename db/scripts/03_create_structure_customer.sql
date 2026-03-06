/* 
    SCRIPT DDL: 03_create_structure_customer.sql
    DATABASE: [demo_utm_DGBC]
    TARGET: MS SQL Server 2022 Express
    AUTHOR: Database Architect (Gemini CLI)
    DESCRIPTION: Extiende el modelo de datos para incluir el módulo de Clientes (Lealtad).
    ESTRUCTURA:
        - Tabla [Clientes]: Almacena información de contacto y estado del cliente.
        - Alteración [Venta]: Vincula cada venta con un cliente específico (Relación 1:N).
    
    EQUIVALENCIA .NET:
    - Esta tabla mapea directamente a la entidad 'Customer' en el dominio.
*/

USE [demo_utm_DGBC];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- =============================================
-- 1. TABLA: Clientes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Clientes]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Clientes] (
        [ClienteID] INT IDENTITY(1,1) NOT NULL,
        [NombreCompleto] NVARCHAR(150) NOT NULL,
        [Email] VARCHAR(100) NOT NULL,
        [EsActivo] BIT NOT NULL DEFAULT 1,
        [FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE(),
        
        -- Primary Key
        CONSTRAINT [PK_Clientes] PRIMARY KEY CLUSTERED ([ClienteID] ASC),
        
        -- Unique Constraints (El Email debe ser único)
        CONSTRAINT [UQ_Clientes_Email] UNIQUE ([Email]),
        
        -- Check Constraints para validación de Email (mínimo '@' y '.')
        CONSTRAINT [CK_Clientes_Email_Formato] CHECK ([Email] LIKE '%_@_%._%')
    );
    
    PRINT 'Tabla [Clientes] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Clientes] ya existe.';
END
GO

-- =============================================
-- 2. EVOLUCIÓN: Modificar [Venta] para incluir ClienteID
-- =============================================
-- Verificamos si la columna ClienteID ya existe en la tabla Venta
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') 
    AND name = 'ClienteID'
)
BEGIN
    -- Agregamos la columna como NULL inicialmente por si existen registros previos
    ALTER TABLE [dbo].[Venta] 
    ADD [ClienteID] INT NULL;
    
    -- Agregamos la Foreign Key (Relación 1 Cliente : N Ventas)
    ALTER TABLE [dbo].[Venta]
    ADD CONSTRAINT [FK_Venta_Clientes] FOREIGN KEY ([ClienteID])
    REFERENCES [dbo].[Clientes] ([ClienteID]);
    
    PRINT 'Columna [ClienteID] y Foreign Key agregadas a la tabla [Venta].';
END
ELSE
BEGIN
    PRINT 'La columna [ClienteID] ya existe en la tabla [Venta].';
END
GO
