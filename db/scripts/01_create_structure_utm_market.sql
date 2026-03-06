/* 
    SCRIPT DDL: 01_create_structure_utm_market.sql
    DATABASE: [demo_utm_DGBC]
    TARGET: MS SQL Server 2022 Express
    AUTHOR: SQL Server Architect (Gemini CLI)
    DESCRIPTION: Genera la estructura base para el sistema UTM Market.
*/

USE [demo_utm_DGBC];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- =============================================
-- 1. TABLA: Producto
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre] NVARCHAR(100) NOT NULL,
        [SKU] VARCHAR(20) NOT NULL,
        [Marca] NVARCHAR(50) NULL,
        [Precio] DECIMAL(19,4) NOT NULL DEFAULT 0.0,
        [Stock] INT NOT NULL DEFAULT 0,
        
        -- Primary Key
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        
        -- Unique Constraints
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        
        -- Check Constraints para integridad de negocio
        CONSTRAINT [CK_Producto_Precio_NoNegativo] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock_NoNegativo] CHECK ([Stock] >= 0)
    );
    
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END
GO

-- =============================================
-- 2. TABLA: Venta
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID] INT IDENTITY(1,1) NOT NULL,
        [Folio] VARCHAR(20) NOT NULL,
        [FechaVenta] DATETIME NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT NOT NULL DEFAULT 0,
        [TotalVenta] DECIMAL(19,4) NOT NULL DEFAULT 0.0,
        [Estatus] TINYINT NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada
        
        -- Primary Key
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        
        -- Unique Constraints
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        
        -- Check Constraints para enumeración de Estatus
        -- Significado de códigos:
        -- 1 = Pendiente (Venta iniciada pero no pagada)
        -- 2 = Completada (Venta pagada y finalizada)
        -- 3 = Cancelada (Venta invalidada por el usuario o sistema)
        CONSTRAINT [CK_Venta_Estatus_Valido] CHECK ([Estatus] IN (1, 2, 3)),
        CONSTRAINT [CK_Venta_TotalVenta_NoNegativo] CHECK ([TotalVenta] >= 0)
    );
    
    PRINT 'Tabla [Venta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Venta] ya existe.';
END
GO

-- =============================================
-- 3. TABLA: DetalleVenta
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID] INT IDENTITY(1,1) NOT NULL,
        [VentaID] INT NOT NULL,
        [ProductoID] INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad] INT NOT NULL,
        [TotalDetalle] DECIMAL(19,4) NOT NULL,
        
        -- Primary Key
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        
        -- Foreign Keys (Relaciones 1:N)
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID]),
        
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),
            
        -- Check Constraints
        CONSTRAINT [CK_DetalleVenta_Precio_NoNegativo] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Cantidad_Positiva] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_Total_NoNegativo] CHECK ([TotalDetalle] >= 0)
    );
    
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END
GO
