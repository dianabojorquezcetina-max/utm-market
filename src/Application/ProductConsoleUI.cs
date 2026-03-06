namespace UTM_Market.Application;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.Entities;
using UTM_Market.Core.UseCases;

/// <summary>
/// Orchestrator for the Product Management UI in the console.
/// Follows C# 14 best practices and maintains clean separation from Program.cs.
/// </summary>
public sealed class ProductConsoleUI(IServiceProvider serviceProvider)
{
    private const string MenuTitle = """
        ==================================================
                   UTM MARKET - PRODUCT MANAGEMENT
        ==================================================
        1. List All Products
        2. Find Product by ID
        3. Register New Product
        4. Consult Low Stock Products (Alert)
        5. Return to Main Menu / Exit
        --------------------------------------------------
        """;

    public async Task RunAsync()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine(MenuTitle);
            Console.Write("Select an option: ");

            var input = Console.ReadLine();
            switch (input)
            {
                case "1": await ListAllProductsAsync(); break;
                case "2": await FindProductByIdAsync(); break;
                case "3": await RegisterProductAsync(); break;
                case "4": await ListLowStockProductsAsync(); break;
                case "5": exit = true; break;
                default:
                    Console.WriteLine("Invalid option. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private async Task ListLowStockProductsAsync()
    {
        Console.WriteLine();
        Console.WriteLine("--- LOW STOCK INVENTORY ALERT ---");
        
        int threshold;
        while (true)
        {
            Console.Write("Enter Stock Threshold (positive integer): ");
            if (int.TryParse(Console.ReadLine(), out threshold) && threshold >= 0) break;
            Console.WriteLine("Invalid input. Please enter a valid non-negative integer.");
        }

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<ILowStockAlertUseCase>();

        Console.WriteLine();
        Console.WriteLine($"Searching for products with stock <= {threshold}...");
        Console.WriteLine();

        bool found = false;
        await foreach (var product in useCase.ExecuteAsync(threshold))
        {
            if (!found)
            {
                Console.WriteLine($"{"ID",-5} | {"NAME",-30} | {"PRICE",-10} | {"STOCK",-5}");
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
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private async Task ListAllProductsAsync()
    {
        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>();

        Console.WriteLine();
        Console.WriteLine("--- PRODUCT LIST ---");
        Console.WriteLine($"{"ID",-5} | {"SKU",-10} | {"NAME",-30} | {"PRICE",-10} | {"STOCK",-5}");
        Console.WriteLine(new string('-', 70));

        await foreach (var product in useCase.ExecuteAsync())
        {
            Console.WriteLine($"{product.ProductID,-5} | {product.SKU,-10} | {product.Name,-30} | {product.Price,10:C} | {product.Stock,5}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private async Task FindProductByIdAsync()
    {
        Console.WriteLine();
        Console.Write("Enter Product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Error: ID must be a valid integer.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return;
        }

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();

        var product = await useCase.ExecuteAsync(id);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {id} not found.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("--- PRODUCT DETAILS ---");
            Console.WriteLine($"ID:    {product.ProductID}");
            Console.WriteLine($"SKU:   {product.SKU}");
            Console.WriteLine($"Name:  {product.Name}");
            Console.WriteLine($"Brand: {product.Brand ?? "N/A"}");
            Console.WriteLine($"Price: {product.Price:C}");
            Console.WriteLine($"Stock: {product.Stock}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private async Task RegisterProductAsync()
    {
        Console.WriteLine();
        Console.WriteLine("--- REGISTER NEW PRODUCT ---");
        
        string name = ReadString("Name: ");
        string sku = ReadString("SKU: ");
        string? brand = ReadOptionalString("Brand (optional): ");
        decimal price = ReadDecimal("Price: ");
        int stock = ReadInt("Initial Stock: ");

        var newProduct = new Product(0, name, sku)
        {
            Brand = brand,
            Price = price,
            Stock = stock
        };

        try
        {
            using var scope = serviceProvider.CreateScope();
            var useCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();

            int id = await useCase.ExecuteAsync(newProduct);
            Console.WriteLine();
            Console.WriteLine($"Success! Product registered with ID: {id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Error during registration: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            Console.WriteLine("Field cannot be empty.");
        }
    }

    private static string? ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= 0) return result;
            Console.WriteLine("Invalid price. Please enter a non-negative number.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result) && result >= 0) return result;
            Console.WriteLine("Invalid number. Please enter a non-negative integer.");
        }
    }
}
