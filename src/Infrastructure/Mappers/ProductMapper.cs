namespace UTM_Market.Infrastructure.Mappers;

using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Provee extensiones de mapeo para la entidad Producto utilizando C# 14 Extension Blocks.
/// Optimizado para Native AOT eliminando el uso de reflexión.
/// </summary>
public static class ProductMapperExtensions
{
    extension (ProductoEntity @this)
    {
        /// <summary>
        /// Transforma una entidad de persistencia en una entidad de dominio.
        /// </summary>
        /// <returns>Una instancia de <see cref="Product"/>.</returns>
        public Product ToDomain() => new(@this.ProductoID, @this.Nombre, @this.SKU)
        {
            Brand = @this.Marca,
            Price = @this.Precio,
            Stock = @this.Stock
        };
    }
}

/// <summary>
/// Provee extensiones de mapeo para el objeto de dominio Product.
/// </summary>
public static class ProductEntityMapperExtensions
{
    extension (Product @this)
    {
        /// <summary>
        /// Transforma un objeto de dominio en una entidad de persistencia.
        /// </summary>
        /// <returns>Una instancia de <see cref="ProductoEntity"/>.</returns>
        public ProductoEntity ToEntity() => new(@this.ProductID, @this.SKU)
        {
            Nombre = @this.Name,
            Marca = @this.Brand,
            Precio = @this.Price,
            Stock = @this.Stock
        };
    }
}
