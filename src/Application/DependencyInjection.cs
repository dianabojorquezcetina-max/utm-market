namespace UTM_Market.Application;

using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.UseCases;

/// <summary>
/// Provee métodos de extensión para el registro de servicios de la capa de aplicación.
/// Utiliza C# 14 Extension Blocks para una sintaxis más limpia.
/// </summary>
public static class ApplicationExtensions
{
    extension (IServiceCollection @this)
    {
        /// <summary>
        /// Registra todos los casos de uso del sistema.
        /// </summary>
        /// <returns>La colección de servicios para encadenamiento.</returns>
        public IServiceCollection AddApplication()
        {
            // Product Use Cases
            @this.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
            @this.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
            @this.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
            @this.AddScoped<IFindProductsUseCase, FindProductsUseCaseImpl>();
            @this.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
            @this.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();
            @this.AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>();

            // Sale Use Cases
            @this.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
            @this.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
            @this.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
            @this.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
            @this.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

            // Customer Use Cases
            @this.AddScoped<IGetAllCustomersUseCase, GetAllCustomersUseCaseImpl>();
            @this.AddScoped<IGetCustomerByEmailUseCase, GetCustomerByEmailUseCaseImpl>();
            @this.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCaseImpl>();

            return @this;
        }
    }
}
