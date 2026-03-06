using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTM_Market.Infrastructure;
using UTM_Market.Application;
using UTM_Market.Core.UseCases;
using UTM_Market.Core.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;

// Configuración lineal del Host para .NET 10 (HostApplicationBuilder)
var builder = Host.CreateApplicationBuilder(args);

// Carga explícita de User Secrets en desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// Registro de servicios de infraestructura y aplicación mediante Extension Blocks (C# 14)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

// Registro de las UIs de Consola (Orquestadores)
builder.Services.AddSingleton<ProductConsoleUI>();
builder.Services.AddSingleton<CustomerConsoleUI>();

// Construcción del Host
using var host = builder.Build();

// Main Menu Loop
bool exitApp = false;
var productUI = host.Services.GetRequiredService<ProductConsoleUI>();
var customerUI = host.Services.GetRequiredService<CustomerConsoleUI>();

const string MainMenu = """
    ==================================================
              UTM MARKET - CLEAN ARCHITECTURE
    ==================================================
    1. Gestión de Productos (Inventario)
    2. Gestión de Clientes
    3. Consultar productos con bajo inventario
    4. Consultar Historial de Ventas por Fecha
    5. Salir
    --------------------------------------------------
    """;

while (!exitApp)
{
    Console.Clear();
    Console.WriteLine(MainMenu);
    Console.Write("Seleccione una opción: ");
    
    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            await productUI.RunAsync();
            break;
        case "2":
            await customerUI.RunAsync();
            break;
        case "3":
            await HandleLowStockAlertAsync(host.Services);
            break;
        case "4":
            await HandleSalesHistoryAsync(host.Services);
            break;
        case "5":
            exitApp = true;
            break;
        default:
            Console.WriteLine("Opción inválida. Presione cualquier tecla para continuar...");
            Console.ReadKey();
            break;
    }
}

Console.WriteLine("Cerrando aplicación. ¡Adiós!");

async Task HandleLowStockAlertAsync(IServiceProvider serviceProvider)
{
    Console.WriteLine();
    Console.WriteLine("--- ALERTA DE BAJO INVENTARIO ---");
    
    int threshold;
    while (true)
    {
        Console.Write("Ingrese el Umbral de Stock (entero positivo): ");
        if (int.TryParse(Console.ReadLine(), out threshold) && threshold >= 0) break;
        Console.WriteLine("Entrada inválida. Por favor, ingrese un número entero no negativo.");
    }

    // Inyectar ILowStockAlertUseCase a través de un IServiceScope manual
    using var scope = serviceProvider.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<ILowStockAlertUseCase>();

    Console.WriteLine();
    Console.WriteLine($"Buscando productos con stock <= {threshold}...");
    Console.WriteLine();

    bool found = false;
    await foreach (var product in useCase.ExecuteAsync(threshold))
    {
        if (!found)
        {
            Console.WriteLine($"{"ID",-5} | {"NOMBRE",-30} | {"PRECIO",-10} | {"STOCK",-5}");
            Console.WriteLine(new string('-', 60));
            found = true;
        }
        Console.WriteLine($"{product.ProductID,-5} | {product.Name,-30} | {product.Price,10:C} | {product.Stock,5}");
    }

    if (!found)
    {
        Console.WriteLine("No se encontraron productos con stock crítico.");
    }

    Console.WriteLine();
    Console.WriteLine("Presione cualquier tecla para continuar...");
    Console.ReadKey();
}

async Task HandleSalesHistoryAsync(IServiceProvider serviceProvider)
{
    Console.WriteLine();
    Console.WriteLine("--- CONSULTAR HISTORIAL DE VENTAS POR FECHA ---");

    DateTime startDate = ReadDate("Fecha de Inicio (formato: yyyy-MM-dd): ");
    DateTime endDate;
    
    while (true)
    {
        endDate = ReadDate("Fecha de Fin (formato: yyyy-MM-dd): ");
        if (endDate >= startDate) break;
        Console.WriteLine("Error: La Fecha de Fin no puede ser anterior a la Fecha de Inicio.");
    }

    var filter = new SaleFilter(startDate, endDate);

    // Inyectar IFetchSalesByFilterUseCase a través de un IServiceScope manual
    using var scope = serviceProvider.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IFetchSalesByFilterUseCase>();

    Console.WriteLine();
    Console.WriteLine($"Buscando ventas desde {startDate:yyyy-MM-dd} hasta {endDate:yyyy-MM-dd}...");
    Console.WriteLine();

    bool found = false;
    decimal grandTotal = 0;
    int count = 0;

    await foreach (var sale in useCase.ExecuteAsync(filter))
    {
        if (!found)
        {
            // Visualización tabular con Raw String Literals (Encabezado)
            Console.WriteLine("""
                ------------------------------------------------------------
                FOLIO                | FECHA               | MONTO TOTAL
                ------------------------------------------------------------
                """);
            found = true;
        }

        // Formato: Folio (Izquierda), Fecha (Centro), Monto (Derecha)
        Console.WriteLine($"{sale.Folio,-20} | {sale.SaleDate,-19:dd/MM/yyyy HH:mm:ss} | {sale.TotalSale,11:C}");
        grandTotal += sale.TotalSale;
        count++;
    }

    if (!found)
    {
        Console.WriteLine("No se encontraron ventas en el rango de fechas especificado.");
    }
    else
    {
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine($"TOTAL DE VENTAS EN EL PERÍODO ({count}): {grandTotal,24:C}");
        Console.WriteLine("------------------------------------------------------------");
    }

    Console.WriteLine();
    Console.WriteLine("Presione cualquier tecla para continuar...");
    Console.ReadKey();
}

DateTime ReadDate(string prompt)
{
    int attempts = 0;
    while (attempts < 3)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }
        attempts++;
        Console.WriteLine($"Entrada inválida. Formato esperado: yyyy-MM-dd. Intentos restantes: {3 - attempts}");
    }
    
    Console.WriteLine("Máximo de intentos alcanzado. Usando fecha actual.");
    return DateTime.Today;
}
