/* 
    SCRIPT SEEDER: 04_seeder_customer.sql
    DATABASE: [demo_utm_DGBC]
    TARGET: MS SQL Server 2022 Express
    AUTHOR: Database Architect (Gemini CLI)
    DESCRIPTION: Carga de datos iniciales para el módulo de Clientes (Lealtad) - Mercado MX 2025.
*/

USE [demo_utm_DGBC];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Limpieza de datos existentes
    -- Nota: Se asume que no hay ventas vinculadas que impidan el borrado o se manejan en cascada/manual.
    DELETE FROM [dbo].[Clientes];
    DBCC CHECKIDENT ('[dbo].[Clientes]', RESEED, 0);

    PRINT 'Limpieza de tabla [Clientes] completada.';

    -- 2. Inserción de Clientes
    SET IDENTITY_INSERT [dbo].[Clientes] ON;
INSERT INTO [dbo].[Clientes] ([ClienteID], [NombreCompleto], [Email], [EsActivo], [FechaRegistro]) VALUES
(1, 'Santiago Hernández García', 'santiago.hernandez@gmail.com', 1, '2024-10-15T14:30:00'),
(2, 'Sofía Martínez López', 'sofia.martinez@outlook.com', 1, '2024-11-02T10:15:00'),
(3, 'Mateo González Pérez', 'mateo.gonzalez@itmerida.edu.mx', 1, '2024-11-20T16:45:00'),
(4, 'Valentina Ramírez Sánchez', 'valentina.ramirez@gmail.com', 1, '2024-12-05T09:20:00'),
(5, 'Sebastian Rodríguez Torres', 'sebastian.rodriguez@outlook.com', 1, '2024-12-28T18:10:00'),
(6, 'Ximena Flores Díaz', 'ximena.flores@itmerida.edu.mx', 1, '2025-01-08T11:30:00'),
(7, 'Diego Morales Ruiz', 'diego.morales@gmail.com', 1, '2025-01-20T15:00:00'),
(8, 'Regina Castro Méndez', 'regina.castro@outlook.com', 1, '2025-02-05T13:40:00'),
(9, 'Emiliano Vázquez Ortiz', 'emiliano.vazquez@itmerida.edu.mx', 1, '2025-02-15T10:00:00'),
(10, 'Renata Jiménez Moreno', 'renata.jimenez@gmail.com', 1, '2024-10-25T17:20:00'),
(11, 'Leonardo Álvarez Romero', 'leonardo.alvarez@outlook.com', 1, '2024-11-12T08:50:00'),
(12, 'Camila Herrera Navarro', 'camila.herrera@itmerida.edu.mx', 1, '2024-11-30T14:15:00'),
(13, 'Daniel Medina Domínguez', 'daniel.medina@gmail.com', 1, '2024-12-15T12:05:00'),
(14, 'Isabella Castillo Ramos', 'isabella.castillo@outlook.com', 1, '2025-01-02T16:30:00'),
(15, 'Andrés Velázquez Aguilar', 'andres.velazquez@itmerida.edu.mx', 1, '2025-01-25T11:45:00'),
(16, 'Mariana Rojas Salazar', 'mariana.rojas@gmail.com', 1, '2025-02-10T09:10:00'),
(17, 'Juan Pablo Luna Vargas', 'jpablo.luna@outlook.com', 1, '2024-10-31T15:55:00'),
(18, 'Victoria Parra Mendoza', 'victoria.parra@itmerida.edu.mx', 1, '2024-11-18T13:20:00'),
(19, 'Matías Guerrero Soto', 'matias.guerrero@gmail.com', 1, '2024-12-10T10:40:00'),
(20, 'Natalia Cortés Ortega', 'natalia.cortes@outlook.com', 1, '2025-01-12T17:15:00'),
(21, 'Nicolás Silva Estrada', 'nicolas.silva@itmerida.edu.mx', 1, '2025-01-30T08:25:00'),
(22, 'Fernanda Lara Núñez', 'fernanda.lara@gmail.com', 1, '2025-02-20T14:50:00'),
(23, 'Julián Santos Ibáñez', 'julian.santos@outlook.com', 1, '2024-11-05T11:10:00'),
(24, 'Paulina Ferrer Ríos', 'paulina.ferrer@itmerida.edu.mx', 1, '2024-12-20T16:00:00'),
(25, 'Gael Cabrera Vega', 'gael.cabrera@gmail.com', 1, '2025-01-15T09:35:00'),
(26, 'Alessandra Serrano Bravo', 'alessandra.serrano@outlook.com', 1, '2025-02-02T12:45:00'),
(27, 'Bruno Montes Delgado', 'bruno.montes@itmerida.edu.mx', 1, '2024-10-20T15:25:00'),
(28, 'Ivanna Robles Reyes', 'ivanna.robles@gmail.com', 0, '2024-11-25T14:00:00'),
(29, 'Francisco Javier Peña Calvo', 'javier.pena@outlook.com', 0, '2024-12-12T11:50:00'),
(30, 'Luciana Cruz Solís', 'luciana.cruz@itmerida.edu.mx', 0, '2025-01-05T13:15:00');

    SET IDENTITY_INSERT [dbo].[Clientes] OFF;

    -- 3. Reseeding para sincronizar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[Clientes]', RESEED, 30);

    COMMIT TRANSACTION;
    PRINT 'Carga de datos semilla en [Clientes] exitosa.';

    -- 4. Validación Final
    SELECT COUNT(*) AS TotalClientes FROM [dbo].[Clientes];
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'Error detectado en la carga de datos: ' + ERROR_MESSAGE();
END CATCH;
GO
