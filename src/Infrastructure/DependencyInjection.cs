namespace UTM_Market.Infrastructure;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTM_Market.Infrastructure.Data;
using System;

using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Repositories;

/// <summary>
/// Provee métodos de extensión para el registro de servicios de infraestructura.
/// Utiliza C# 14 Extension Blocks para una sintaxis más limpia.
/// </summary>
public static class InfrastructureExtensions
{
    extension (IServiceCollection @this)
    {
        /// <summary>
        /// Registra los servicios relacionados con el acceso a datos.
        /// </summary>
        /// <param name="configuration">Instancia de configuración para leer secretos.</param>
        /// <returns>La colección de servicios para encadenamiento.</returns>
        public IServiceCollection AddInfrastructure(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            @this.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory 
            { 
                ConnectionString = connectionString ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' no encontrada.")
            });

            // Registro de repositorios
            @this.AddScoped<IProductRepository, ProductRepositoryImpl>();
            @this.AddScoped<ISaleRepository, SaleRepositoryImpl>();
            @this.AddScoped<ICustomerRepository, CustomerRepository>();

            return @this;
        }
    }
}
