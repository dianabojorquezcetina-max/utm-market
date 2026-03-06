/* 
    SCRIPT SEED DATA: 02_seed_data_utm_market.sql
    DATABASE: [demo_utm_DGBC]
    TARGET: MS SQL Server 2022 Express
    AUTHOR: SQL Server Architect (Gemini CLI)
    DESCRIPTION: Carga inicial de 250 productos (Canasta BÃ¡sica MÃ©xico 2025).
*/

USE [demo_utm_DGBC];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    PRINT 'Iniciando limpieza de datos previos...';
    
    -- Eliminar detalles de venta relacionados para permitir limpieza de productos
    IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
    BEGIN
        DELETE FROM [dbo].[DetalleVenta];
    END

    -- Limpieza de la tabla Producto
    DELETE FROM [dbo].[Producto];
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);

    PRINT 'Limpieza completada. Iniciando inserciÃ³n de 250 productos...';

    SET IDENTITY_INSERT [dbo].[Producto] ON;

    -- BLOQUE 1: REFRESCOS (25%) - 50 PRODUCTOS
    INSERT INTO [dbo].[Producto] (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
    (1, 'Coca-Cola 600ml', '7501055300075', 'Coca-Cola', 19.50, 100),
    (2, 'Coca-Cola 2.5L NR', '7501055300587', 'Coca-Cola', 42.00, 50),
    (3, 'Coca-Cola Zero 600ml', '7501055303786', 'Coca-Cola', 18.50, 40),
    (4, 'Coca-Cola Light 600ml', '7501055310869', 'Coca-Cola', 18.50, 30),
    (5, 'Pepsi 600ml', '7501031302734', 'Pepsi', 17.00, 80),
    (6, 'Pepsi 2.5L', '7501031302741', 'Pepsi', 38.00, 45),
    (7, 'Fanta Naranja 600ml', '7501055301218', 'Fanta', 16.50, 60),
    (8, 'Sidral Mundet 600ml', '7501055301829', 'Sidral Mundet', 17.00, 50),
    (9, 'Sprite 600ml', '7501055301553', 'Sprite', 16.50, 45),
    (10, 'Seven Up 600ml', '7501031301713', '7Up', 16.50, 40),
    (11, 'Dr Pepper 600ml', '7501031301232', 'Dr Pepper', 19.50, 20),
    (12, 'Mirinda Naranja 600ml', '7501031302215', 'Mirinda', 16.50, 35),
    (13, 'Fresca Toronja 600ml', '7501055301232', 'Fresca', 16.50, 40),
    (14, 'Manzanita Sol 600ml', '7501031303243', 'Manzanita Sol', 16.50, 35),
    (15, 'Sangría Casera 600ml', '7501031304219', 'Peñafiel', 18.50, 30),
    (16, 'Peñafiel Mineral 600ml', '7501031305216', 'Peñafiel', 16.00, 55),
    (17, 'Squirt 600ml', '7501031306213', 'Squirt', 17.50, 50),
    (18, 'Jarritos Fruit Punch 600ml', '7501041401214', 'Jarritos', 14.50, 40),
    (19, 'Jarritos Mandarina 600ml', '7501041402211', 'Jarritos', 14.50, 40),
    (20, 'Jarritos Tamarindo 600ml', '7501041403218', 'Jarritos', 14.50, 40),
    (21, 'Boing Guayaba 500ml', '7501041404215', 'Boing', 15.00, 35),
    (22, 'Boing Mango 500ml', '7501041405212', 'Boing', 15.00, 35),
    (23, 'Boing Uva 500ml', '7501041406219', 'Boing', 15.00, 30),
    (24, 'BeLight Jamaica 1.5L', '7501031307210', 'BeLight', 22.00, 25),
    (25, 'Bonafont 1L', '7501031308217', 'Bonafont', 14.00, 150),
    (26, 'Bonafont 1.5L', '7501031309214', 'Bonafont', 18.50, 100),
    (27, 'Ciel 600ml', '7501055303212', 'Ciel', 12.00, 120),
    (28, 'Levité Pepino Limón 1L', '7501031310210', 'Bonafont', 19.00, 40),
    (29, 'Pura Pura 1L', '7501055304219', 'Pura Pura', 11.00, 80),
    (30, 'Powerade Mora Azul 600ml', '7501055305216', 'Powerade', 24.50, 45),
    (31, 'Gatorade Ponche 600ml', '7501031311217', 'Gatorade', 25.50, 45),
    (32, 'Electrolit Coco 625ml', '7501041407216', 'Pisa', 28.50, 60),
    (33, 'Electrolit Fresa 625ml', '7501041408213', 'Pisa', 28.50, 60),
    (34, 'Jumex Mango 473ml', '7501013101211', 'Jumex', 18.00, 50),
    (35, 'Jumex Durazno 473ml', '7501013102218', 'Jumex', 18.00, 50),
    (36, 'Del Valle Naranja 400ml', '7501055306213', 'Del Valle', 17.50, 40),
    (37, 'Ameyal Fresa-Kiwi 600ml', '7501055307210', 'Ameyal', 13.50, 30),
    (38, 'Victoria 1.2L NR', '7501064112119', 'Grupo Modelo', 48.00, 24),
    (39, 'Corona Extra 355ml NR', '7501064113116', 'Grupo Modelo', 22.00, 48),
    (40, 'Modelo Especial 355ml Lata', '7501064114113', 'Grupo Modelo', 25.00, 48),
    (41, 'Tecate Original 355ml Lata', '7501089115112', 'Heineken', 21.00, 60),
    (42, 'Heineken 355ml NR', '7501089116119', 'Heineken', 26.00, 36),
    (43, 'Indio 355ml Lata', '7501089117116', 'Heineken', 20.00, 60),
    (44, 'Red Bull 250ml', '9002490101215', 'Red Bull', 48.00, 30),
    (45, 'Monster Energy 473ml', '7499462101212', 'Monster', 45.00, 30),
    (46, 'Vive 100 400ml', '7501041409210', 'Quala', 16.00, 50),
    (47, 'Predator Energy 473ml', '7501041410216', 'Monster', 22.00, 40),
    (48, 'Topo Chico Mineral 355ml NR', '7501055308217', 'Coca-Cola', 19.00, 40),
    (49, 'Peñafiel Toronja 600ml', '7501031312214', 'Peñafiel', 18.00, 35),
    (50, 'Fuze Tea Limón 600ml', '7501055309214', 'Coca-Cola', 17.50, 30);
    -- BLOQUE 2: BOTANAS (20%) - 50 PRODUCTOS
    INSERT INTO [dbo].[Producto] (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
    (51, 'Sabritas Original 42g', '7501011111111', 'Sabritas', 22.00, 80),
    (52, 'Sabritas Crema y Especias 42g', '7501011111210', 'Sabritas', 22.00, 70),
    (53, 'Doritos Nacho 58g', '7501011111319', 'Sabritas', 21.00, 90),
    (54, 'Cheetos Torciditos 48g', '7501011111418', 'Sabritas', 18.00, 100),
    (55, 'Ruffles Queso 50g', '7501011111517', 'Sabritas', 22.00, 75),
    (56, 'Tostitos Salsa Verde 65g', '7501011111616', 'Sabritas', 24.00, 60),
    (57, 'Churrumais con Limón 50g', '7501011111715', 'Sabritas', 15.00, 110),
    (58, 'Pake-t-xo 185g', '7501011111814', 'Sabritas', 65.00, 30),
    (59, 'Takis Fuego 62g', '7501030412113', 'Barcel', 20.00, 100),
    (60, 'Runners 62g', '7501030412212', 'Barcel', 19.00, 80),
    (61, 'Chip s Sal de Mar 50g', '7501030412311', 'Barcel', 23.00, 50),
    (62, 'Hot Nuts Original 50g', '7501030412410', 'Barcel', 17.00, 65),
    (63, 'Kiwis 50g', '7501030412519', 'Barcel', 18.00, 45),
    (64, 'Papas Barcel Sal 50g', '7501030412618', 'Barcel', 21.00, 55),
    (65, 'Toreadas Chiles Secos 50g', '7501030412717', 'Barcel', 23.00, 40),
    (66, 'Takis Blue Heat 62g', '7501030412816', 'Barcel', 20.00, 60),
    (67, 'Karate Japones 124g', '7501030412915', 'Barcel', 28.00, 40),
    (68, 'Palomitas ACT II Mantequilla 80g', '0761501111115', 'ACT II', 19.50, 70),
    (69, 'Cacahuates Mafer Salados 65g', '7501011111913', 'Mafer', 26.00, 35),
    (70, 'Karameladas 100g', '7501030413011', 'Barcel', 24.00, 30),
    (71, 'Cacahuate Japones De la Rosa 50g', '7501021111219', 'De la Rosa', 12.00, 100),
    (72, 'Mazapan De la Rosa 28g', '7501021111318', 'De la Rosa', 8.50, 150),
    (73, 'Pulparindo Grande 26g', '7501021111417', 'De la Rosa', 7.00, 200),
    (74, 'Pelon Pelo Rico 35g', '0340001111118', 'Hershey s', 14.00, 120),
    (75, 'Trident Yerbabuena 12s', '7501001111211', 'Trident', 18.00, 100),
    (76, 'Clorets 2 pastillas', '7501001111310', 'Clorets', 4.00, 300),
    (77, 'Halls Cherry 9s', '7501001111419', 'Halls', 16.00, 80),
    (78, 'Bubbaloo Fresa 1pza', '7501001111518', 'Bubbaloo', 2.50, 400),
    (79, 'Skwinkles Rellenos 26g', '7501011112019', 'Lucas', 15.00, 70),
    (80, 'Lucas Muecas Chamoy 24g', '7501011112118', 'Lucas', 16.00, 60),
    (81, 'Rockaleta Paleta', '7501011112217', 'Sonric s', 10.00, 100),
    (82, 'Gudu Pop Azul', '7501011112316', 'Sonric s', 6.00, 120),
    (83, 'Totis Sal y Limon 25g', '7501011112415', 'Totis', 8.00, 150),
    (84, 'Donitas Totis 25g', '7501011112514', 'Totis', 8.00, 140),
    (85, 'Pistaches Wonderful 100g', '0141131111112', 'Wonderful', 85.00, 20),
    (86, 'Nueces de la India Mafer 65g', '7501011112613', 'Mafer', 55.00, 25),
    (87, 'Kinder Sorpresa 20g', '80135811', 'Kinder', 35.00, 40),
    (88, 'Kinder Delice 39g', '80135828', 'Kinder', 22.00, 50),
    (89, 'Ferrero Rocher 3pzas', '80135835', 'Ferrero', 48.00, 25),
    (90, 'Carlos V Chocolate 18g', '7501058611116', 'Nestle', 12.00, 100),
    (91, 'Snickers 52g', '0400001111114', 'Mars', 24.00, 60),
    (92, 'Milky Way 52g', '0400001111213', 'Mars', 24.00, 55),
    (93, 'M&Ms Cacahuate 44g', '0400001111312', 'Mars', 25.00, 50),
    (94, 'Hershey s Leche 40g', '0340001111217', 'Hershey s', 22.00, 45),
    (95, 'Kit Kat 41.5g', '7501058611215', 'Nestle', 25.00, 40),
    (96, 'Crunch Chocolate 40g', '7501058611314', 'Nestle', 22.00, 40),
    (97, 'Duvalin Trisabor 12g', '7501021111516', 'Ricolino', 6.00, 180),
    (98, 'Paleta Payaso 45g', '7501021111615', 'Ricolino', 22.00, 50),
    (99, 'Bubu Lubu 35g', '7501021111714', 'Ricolino', 15.00, 70),
    (100, 'Panditas Clasicos 45g', '7501021111813', 'Ricolino', 18.00, 80);
    -- BLOQUE 3: LÁCTEOS (15%) Y PANADERÍA (15%) - 50 PRODUCTOS
    INSERT INTO [dbo].[Producto] (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
    (101, 'Leche Alpura Clásica 1L', '7501002111111', 'Alpura', 28.50, 60),
    (102, 'Leche Alpura Semidescremada 1L', '7501002111210', 'Alpura', 28.50, 50),
    (103, 'Leche Lala Entera 1L', '7501020111111', 'Lala', 29.00, 70),
    (104, 'Leche Lala Deslactosada 1L', '7501020111210', 'Lala', 31.00, 80),
    (105, 'Leche Lala Light 1L', '7501020111319', 'Lala', 30.50, 40),
    (106, 'Yoghurt Danone Fresa 220g Beber', '7501032311117', 'Danone', 14.50, 60),
    (107, 'Yoghurt Danup Fresa 450g', '7501032311216', 'Danone', 24.00, 45),
    (108, 'Yoghurt Yoplait Fresa 242g Beber', '7501017011116', 'Yoplait', 13.50, 50),
    (109, 'Yakult 80ml 5 Pack', '7501041111113', 'Yakult', 48.00, 30),
    (110, 'Crema Alpura 200ml', '7501002111319', 'Alpura', 19.50, 40),
    (111, 'Mantequilla Lala 90g con Sal', '7501020111418', 'Lala', 26.00, 35),
    (112, 'Queso Panela La Villita 400g', '7501041211110', 'La Villita', 75.00, 15),
    (113, 'Queso Americano Nutrileche 140g', '7501020111517', 'Nutrileche', 24.50, 40),
    (114, 'Philadelphia Queso Crema 180g', '7501020111616', 'Kraft', 45.00, 30),
    (115, 'Activia Ciruela Pasa 220g', '7501032311315', 'Danone', 16.50, 40),
    (116, 'Nido Kinder 1.2kg', '7501058611413', 'Nestle', 245.00, 10),
    (117, 'Media Crema Nestle 190g', '7501058611512', 'Nestle', 18.50, 50),
    (118, 'Leche Evaporada Carnation 360g', '7501058611611', 'Nestle', 25.00, 60),
    (119, 'Leche Condensada La Lechera 375g', '7501058611710', 'Nestle', 32.00, 40),
    (120, 'Yoghurt Lala Griego Natural 125g', '7501020111715', 'Lala', 15.00, 30),
    (121, 'Danonino Fresa 42g 4 Pack', '7501032311414', 'Danone', 28.00, 25),
    (122, 'Margarina Primavera 190g', '7501041211219', 'Primavera', 22.00, 30),
    (123, 'Queso Oaxaca La Villita 200g', '7501041211318', 'La Villita', 48.00, 20),
    (124, 'Chocomilk 400g Bolsa', '7501041211417', 'Chocomilk', 65.00, 25),
    (125, 'Nesquik Chocolate 400g Bolsa', '7501058611819', 'Nestle', 62.00, 25),
    (126, 'Pan Bimbo Blanco Grande 680g', '7501000111113', 'Bimbo', 58.00, 50),
    (127, 'Pan Bimbo Integral Grande 620g', '7501000111212', 'Bimbo', 62.00, 40),
    (128, 'Donas Bimbo 4pzas', '7501000111311', 'Bimbo', 24.00, 45),
    (129, 'Gansito Marinela 50g', '7501000111410', 'Marinela', 22.00, 80),
    (130, 'Pingüinos Marinela 80g 2pzas', '7501000111519', 'Marinela', 26.00, 70),
    (131, 'Choco Roles Marinela 80g 2pzas', '7501000111618', 'Marinela', 26.00, 60),
    (132, 'Submarinos Vainilla Marinela 3pzas', '7501000111717', 'Marinela', 24.00, 50),
    (133, 'Barritas Fresa Marinela 67g', '7501000111816', 'Marinela', 21.00, 90),
    (134, 'Principe Marinela 106g', '7501000111915', 'Marinela', 22.00, 100),
    (135, 'Triki-Trakes Marinela 100g', '7501000112011', 'Marinela', 20.00, 85),
    (136, 'Canelitas Marinela 120g', '7501000112110', 'Marinela', 22.00, 75),
    (137, 'Polvorones Marinela 113g', '7501000112219', 'Marinela', 22.00, 65),
    (138, 'Mantecadas Bimbo 4pzas Vainilla', '7501000112318', 'Bimbo', 28.00, 55),
    (139, 'Panque Bimbo Nuez 255g', '7501000112417', 'Bimbo', 65.00, 20),
    (140, 'Roles Cinnabon 2pzas', '7501000112516', 'Bimbo', 32.00, 30),
    (141, 'Nito Bimbo 62g', '7501000112615', 'Bimbo', 22.00, 100),
    (142, 'Medias Noches Bimbo 8pzas', '7501000112714', 'Bimbo', 45.00, 40),
    (143, 'Pan para Hamburguesa Bimbo 8pzas', '7501000112813', 'Bimbo', 55.00, 35),
    (144, 'Tostado Clásico Bimbo 210g', '7501000112912', 'Bimbo', 38.00, 25),
    (145, 'Galletas Maria Gamesa 170g', '7501003111110', 'Gamesa', 21.00, 150),
    (146, 'Galletas Emperador Chocolate 101g', '7501003111219', 'Gamesa', 22.00, 120),
    (147, 'Galletas Saladitas Gamesa 186g', '7501003111318', 'Gamesa', 24.00, 100),
    (148, 'Galletas Chokis Chocolate 63g', '7501003111417', 'Gamesa', 20.00, 90),
    (149, 'Galletas Arcoiris Gamesa 75g', '7501003111516', 'Gamesa', 21.00, 80),
    (150, 'Galletas Mamut 44g', '7501003111615', 'Gamesa', 15.00, 110);
    -- BLOQUE 4: ABARROTES (15%) E HIGIENE (10%) - 50 PRODUCTOS
    INSERT INTO [dbo].[Producto] (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
    (151, 'Arroz SOS Integral 1kg', '7501004111119', 'SOS', 35.00, 100),
    (152, 'Frijol Isadora Bayos Refritos 430g', '7501005111118', 'Isadora', 22.50, 80),
    (153, 'Pasta La Moderna Spaghetti 200g', '7501006111117', 'La Moderna', 12.00, 200),
    (154, 'Aceite Capullo 1L Canola', '7501007111116', 'Capullo', 48.00, 60),
    (155, 'Atún Herdez en Agua 130g', '7501008111115', 'Herdez', 24.50, 150),
    (156, 'Salsa Valentina Amarilla 370ml', '7501009111114', 'Valentina', 18.00, 120),
    (157, 'Ketchup Del Monte 320g', '7501010111113', 'Del Monte', 22.00, 80),
    (158, 'Mayonesa McCormick con Limón 190g', '7501011112712', 'McCormick', 38.00, 70),
    (159, 'Chiles Jalapeños La Costeña 220g', '7501012111111', 'La Costeña', 18.50, 100),
    (160, 'Sal Fina La Fina 1kg', '7501013111111', 'La Fina', 24.00, 150),
    (161, 'Azúcar Morena BC 1kg', '7501014111110', 'BC', 32.00, 100),
    (162, 'Café Soluble Nescafé Clásico 42g', '7501058611918', 'Nestle', 28.00, 90),
    (163, 'Té McCormick Manzanilla 20 sobres', '7501011112811', 'McCormick', 35.00, 50),
    (164, 'Caldo de Pollo Knorr 8 Cubos', '7501001111617', 'Knorr', 18.00, 200),
    (165, 'Sopa Nissin Cup Noodles Pollo 64g', '7501015111119', 'Nissin', 19.50, 150),
    (166, 'Mermelada McCormick Fresa 270g', '7501011112910', 'McCormick', 45.00, 40),
    (167, 'Cereal Zucaritas Kellogg s 300g', '7501016111114', 'Kellogg s', 58.00, 45),
    (168, 'Corn Flakes Kellogg s 300g', '7501016111213', 'Kellogg s', 48.00, 50),
    (169, 'Chocolate Abuelita 90g 1 Tablilla', '7501058612014', 'Nestle', 22.00, 80),
    (170, 'Grenetina Sayes 50g', '7501017111113', 'Sayes', 15.00, 60),
    (171, 'Harina Maseca 1kg', '7501018111112', 'Maseca', 24.00, 120),
    (172, 'Mole Doña Maria 125g Vaso', '7501008111214', 'Herdez', 28.00, 60),
    (173, 'Pure de Tomate Del Fuerte 210g', '7501008111313', 'Herdez', 11.00, 200),
    (174, 'Vinagre Blanco Barrilito 750ml', '7501019111111', 'Barrilito', 18.00, 50),
    (175, 'Avena Quaker 3-Minutos 400g', '7501003111714', 'Quaker', 32.00, 70),
    (176, 'Papel Higiénico Pétalo Ultra 4 Rollos', '7501043111112', 'Kimberly-Clark', 32.00, 100),
    (177, 'Papel Higiénico Regio Luxury 4 Rollos', '7501043111211', 'Regio', 45.00, 80),
    (178, 'Servilletas Pétalo 100pzas', '7501043111310', 'Kimberly-Clark', 22.00, 120),
    (179, 'Jabón Zote Blanco 400g', '7501021111912', 'La Corona', 28.00, 150),
    (180, 'Jabón Rosa Venus 100g', '7501021112018', 'La Corona', 12.50, 200),
    (181, 'Detergente Ariel Power Liquid 1L', '7501021112117', 'P&G', 65.00, 40),
    (182, 'Detergente Roma 1kg Polvo', '7501021112216', 'La Corona', 38.00, 100),
    (183, 'Suavizante Downy Libre Enjuague 750ml', '7501021112315', 'P&G', 42.00, 50),
    (184, 'Cloro Cloralex El Rendidor 950ml', '7501021112414', 'Alen', 21.00, 120),
    (185, 'Limpiador Fabuloso Lavanda 1L', '7501021112513', 'Colgate-Palmolive', 31.00, 80),
    (186, 'Lavatrastes Axion Limon 400ml', '7501021112612', 'Colgate-Palmolive', 28.00, 70),
    (187, 'Pasta Dental Colgate Triple Accion 75ml', '7501021112711', 'Colgate-Palmolive', 35.00, 100),
    (188, 'Shampoo Pantene Restauracion 200ml', '7501021112810', 'P&G', 55.00, 40),
    (189, 'Desodorante Speed Stick 50g', '7501021112919', 'Colgate-Palmolive', 58.00, 35),
    (190, 'Toallas Femeninas Saba Nocturna 10pzas', '7501021113015', 'Saba', 48.00, 60),
    (191, 'Pañales Huggies Ultra Confort E4 10pzas', '7501021113114', 'Kimberly-Clark', 85.00, 25),
    (192, 'Cepillo Dental Oral-B Indicator 1pza', '7501021113213', 'P&G', 32.00, 50),
    (193, 'Rastrillo Gillette Prestobarba 3', '7501021113312', 'P&G', 28.00, 100),
    (194, 'Alcohol Etílico 70% 250ml', '7501021113411', 'Protec', 22.00, 60),
    (195, 'Algodón Protec 50g', '7501021113510', 'Protec', 18.00, 50),
    (196, 'Crema Nivea Tarro Azul 60ml', '7501021113619', 'Nivea', 45.00, 40),
    (197, 'Gel Ego Black 250ml', '7501021113718', 'Unilever', 32.00, 60),
    (198, 'Fibras Scotch-Brite 2pzas', '7501021113817', '3M', 28.00, 100),
    (199, 'Escoba Económica 1pza', '7501021113916', 'Generico', 45.00, 30),
    (200, 'Foco LED 9W Philips 1pza', '7501021114012', 'Philips', 38.00, 50);
    -- BLOQUE 5: MISCELÁNEA Y COMPLEMENTOS (20%) - 50 PRODUCTOS
    INSERT INTO [dbo].[Producto] (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES
    (201, 'Cargador Universal Micro USB', '7501021114111', 'Steren', 125.00, 15),
    (202, 'Pila Duracell AA 2pzas', '0413331111117', 'Duracell', 85.00, 40),
    (203, 'Pila Energizer AAA 2pzas', '0398001111119', 'Energizer', 82.00, 35),
    (204, 'Audifonos Genericos Blanco', '7501021114210', 'Generico', 45.00, 30),
    (205, 'Encendedor Bic Grande 1pza', '0703301111115', 'Bic', 18.00, 100),
    (206, 'Pegamento Kola-Loka 2g', '7501021114319', 'Kola-Loka', 32.00, 50),
    (207, 'Cinta Adhesiva Tuk 1pza', '7501021114418', 'Tuk', 12.00, 80),
    (208, 'Cuaderno Profesional Raya 100h', '7501021114517', 'Scribe', 45.00, 100),
    (209, 'Pluma Bic Cristal Negra 1pza', '0703301111214', 'Bic', 6.50, 200),
    (210, 'Lapiz Dixon No. 2 1pza', '7501021114616', 'Dixon', 8.00, 150),
    (211, 'Corrector de Cinta 5m', '7501021114715', 'Pelikan', 28.00, 40),
    (212, 'Marcador Permanente Negro', '7501021114814', 'Sharpie', 25.00, 60),
    (213, 'Goma Pelikan Blanca 1pza', '7501021114913', 'Pelikan', 7.50, 100),
    (214, 'Sacapuntas Metalico 1pza', '7501021115019', 'Generico', 10.00, 120),
    (215, 'Tijeras Escolares 1pza', '7501021115118', 'Generico', 18.00, 50),
    (216, 'Tarjetas de Regalo Google Play ', '7501021115217', 'Google', 100.00, 20),
    (217, 'Tarjeta Spotify 1 Mes', '7501021115316', 'Spotify', 115.00, 15),
    (218, 'Tarjeta Xbox Game Pass 1 Mes', '7501021115415', 'Microsoft', 149.00, 10),
    (219, 'Vaso Termico 20oz Unicel 1pza', '7501021115514', 'Reyma', 2.50, 300),
    (220, 'Plato Pastelero Unicel 25pzas', '7501021115613', 'Reyma', 28.00, 50),
    (221, 'Tenedor Plastico 25pzas', '7501021115712', 'Generico', 15.00, 100),
    (222, 'Bolsa de Basura Negra 10pzas', '7501021115811', 'Generico', 35.00, 40),
    (223, 'Caja de Cerillos La Central 1pza', '7501021115910', 'La Central', 4.50, 200),
    (224, 'Pastillas Halls Menta 1pza', '7501021116016', 'Halls', 16.00, 80),
    (225, 'Clorets 4s 1pza', '7501021116115', 'Clorets', 8.00, 100),
    (226, 'Nutella 350g', '80135842', 'Ferrero', 95.00, 25),
    (227, 'Crema de Cacahuate Aladino 350g', '7501021116214', 'Aladino', 65.00, 30),
    (228, 'Paleta Magnum Clasica 90ml', '7501021116313', 'Holanda', 48.00, 40),
    (229, 'Cornetto Vainilla 90ml', '7501021116412', 'Holanda', 35.00, 45),
    (230, 'Sándwich Helado Holanda 100ml', '7501021116511', 'Holanda', 22.00, 50),
    (231, 'Hielo Bolsa 5kg', '7501021116610', 'Generico', 35.00, 20),
    (232, 'Galon de Agua Ciel 5L', '7501055310210', 'Ciel', 45.00, 30),
    (233, 'E-Pura 5L', '7501031313211', 'E-Pura', 44.00, 30),
    (234, 'Electrolit Uva 625ml', '7501041411213', 'Pisa', 28.50, 50),
    (235, 'Peñafiel Fresa 600ml', '7501031314218', 'Peñafiel', 18.00, 40),
    (236, 'Jugo Jumex Manzana 473ml', '7501013103215', 'Jumex', 18.00, 50),
    (237, 'Barra Nutri-Grain Fresa 37g', '7501016111312', 'Kellogg s', 15.00, 80),
    (238, 'Avena Quaker con Manzana 40g', '7501003111813', 'Quaker', 12.00, 100),
    (239, 'Tostaditas Sanissimo 100g', '7501000113018', 'Sanissimo', 28.00, 60),
    (240, 'Salmas 3 Paquetes', '7501000113117', 'Sanissimo', 18.00, 100),
    (241, 'Chupirul Paleta 1pza', '7501021116719', 'Ricolino', 5.00, 150),
    (242, 'Kranky Ricolino 30g', '7501021116818', 'Ricolino', 15.00, 90),
    (243, 'Chocoretas Ricolino 30g', '7501021116917', 'Ricolino', 15.00, 90),
    (244, 'Pinguinos Cookies & Cream 80g', '7501000113216', 'Marinela', 26.00, 40),
    (245, 'Chocotorro 50g', '7501000113315', 'Marinela', 22.00, 40),
    (246, 'Dalmata 50g', '7501000113414', 'Marinela', 22.00, 40),
    (247, 'Pinguinos 2:1 Pack', '7501000113513', 'Marinela', 48.00, 20),
    (248, 'Sabritas Flamin Hot 42g', '7501011112117', 'Sabritas', 22.00, 60),
    (249, 'Churrumais con Limon 185g', '7501011112216', 'Sabritas', 45.00, 30),
    (250, 'Takis Fuego Bolsa Familiar 200g', '7501030413110', 'Barcel', 62.00, 25);

    SET IDENTITY_INSERT [dbo].[Producto] OFF;
    
    -- Sincronizar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 250);

    COMMIT TRANSACTION;
    PRINT '¡Inserción de 250 productos completada exitosamente!';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: No se pudo completar la inserción de datos semilla.';
    SELECT ERROR_NUMBER() AS ErrorNumber, ERROR_MESSAGE() AS ErrorMessage;
END CATCH
GO
