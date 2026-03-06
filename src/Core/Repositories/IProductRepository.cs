namespace UTM_Market.Core.Repositories;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

/// <summary>
/// Contrato de repositorio para la gestión de productos en el sistema.
/// Implementación pura de dominio desacoplada de la persistencia.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos disponibles en forma de flujo asíncrono (streaming).
    /// Optimizado para .NET 10 para reducir el uso de memoria en colecciones grandes.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>Un <see cref="IAsyncEnumerable{Product}"/> para iteración eficiente.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un producto específico por su identificador único de base de datos.
    /// </summary>
    /// <param name="id">ID autonumérico del producto.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>La instancia de <see cref="Product"/> si existe; de lo contrario, null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca productos que coincidan con los criterios especificados.
    /// </summary>
    /// <param name="filter">Objeto con los criterios de filtrado (Nombre, SKU, Marca, etc.).</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>Un flujo asíncrono de productos que coinciden con los criterios.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Objeto de dominio a persistir.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>El ID asignado por el almacén de datos.</returns>
    Task<int> AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza la información comercial de un producto existente.
    /// </summary>
    /// <param name="product">Objeto de dominio con los cambios aplicados.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si la actualización fue exitosa; False en caso contrario.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realiza una actualización atómica del inventario disponible.
    /// Útil para procesos de ventas o auditorías donde solo se modifica el Stock.
    /// </summary>
    /// <param name="productId">ID del producto.</param>
    /// <param name="newStock">Cantidad actualizada de existencias.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si el stock se actualizó correctamente.</returns>
    Task<bool> UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken = default);
}

/// <summary>
/// Criterios de filtrado para búsqueda de productos.
/// Utiliza C# 14 Records para inmutabilidad y eficiencia.
/// </summary>
/// <param name="Name">Filtro parcial por nombre.</param>
/// <param name="SKU">Filtro exacto por SKU.</param>
/// <param name="Brand">Filtro por marca.</param>
/// <param name="MinPrice">Límite inferior de precio.</param>
/// <param name="MaxPrice">Límite superior de precio.</param>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null
);
