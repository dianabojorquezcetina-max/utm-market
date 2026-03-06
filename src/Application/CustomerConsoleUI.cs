namespace UTM_Market.Application;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.Entities;
using UTM_Market.Core.UseCases;

/// <summary>
/// Orchestrator for the Customer Management UI in the console.
/// Follows C# 14 best practices and maintains clean separation from Program.cs.
/// </summary>
public sealed class CustomerConsoleUI(IServiceProvider serviceProvider)
{
    private const string MenuTitle = """
        ==================================================
                   UTM MARKET - CUSTOMER MANAGEMENT
        ==================================================
        1. List All Customers
        2. Find Customer by Email
        3. Register New Customer
        4. Return to Main Menu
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
                case "1": await ListAllCustomersAsync(); break;
                case "2": await FindCustomerByEmailAsync(); break;
                case "3": await RegisterCustomerAsync(); break;
                case "4": exit = true; break;
                default:
                    Console.WriteLine("Invalid option. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private async Task ListAllCustomersAsync()
    {
        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetAllCustomersUseCase>();

        Console.WriteLine();
        Console.WriteLine("--- CUSTOMER LIST ---");
        Console.WriteLine($"{"ID",-5} | {"NAME",-30} | {"EMAIL",-40} | {"STATUS",-10}");
        Console.WriteLine(new string('-', 90));

        await foreach (var customer in useCase.ExecuteAsync())
        {
            string status = customer.EsActivo ? "Active" : "Inactive";
            Console.WriteLine($"{customer.ClienteId,-5} | {customer.NombreCompleto,-30} | {customer.Email,-40} | {status,-10}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private async Task FindCustomerByEmailAsync()
    {
        Console.WriteLine();
        string email = ReadEmail("Enter Customer Email: ");

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetCustomerByEmailUseCase>();

        var customer = await useCase.ExecuteAsync(email);
        if (customer == null)
        {
            Console.WriteLine($"Customer with email '{email}' not found.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("--- CUSTOMER DETAILS ---");
            Console.WriteLine($"ID:      {customer.ClienteId}");
            Console.WriteLine($"Name:    {customer.NombreCompleto}");
            Console.WriteLine($"Email:   {customer.Email}");
            Console.WriteLine($"Status:  {(customer.EsActivo ? "Active" : "Inactive")}");
            Console.WriteLine($"Created: {customer.FechaRegistro:yyyy-MM-dd HH:mm:ss}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private async Task RegisterCustomerAsync()
    {
        Console.WriteLine();
        Console.WriteLine("--- REGISTER NEW CUSTOMER ---");
        
        string name = ReadString("Full Name: ");
        string email = ReadEmail("Email Address: ");

        var newCustomer = new Customer(0, name, email);

        try
        {
            using var scope = serviceProvider.CreateScope();
            var useCase = scope.ServiceProvider.GetRequiredService<ICreateCustomerUseCase>();

            var createdCustomer = await useCase.ExecuteAsync(newCustomer);
            Console.WriteLine();
            Console.WriteLine($"Success! Customer registered with ID: {createdCustomer.ClienteId}");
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

    private static string ReadEmail(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && input.Contains('@') && input.Contains('.')) 
                return input.Trim();
            
            Console.WriteLine("Invalid email format. Please try again.");
        }
    }
}
