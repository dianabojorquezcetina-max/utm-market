namespace UTM_Market.Infrastructure.Mappers;

using System.Collections.Generic;
using System.Linq;
using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Provee extensiones de mapeo para la entidad Venta y sus detalles utilizando C# 14 Extension Blocks.
/// Diseñado para alta eficiencia y compatibilidad total con Native AOT.
/// </summary>
public static class SaleMapperExtensions
{
    extension (VentaEntity @this)
    {
        /// <summary>
        /// Transforma una VentaEntity y su colección de detalles en un objeto de dominio Sale.
        /// </summary>
        /// <param name="details">Colección de entidades de detalle asociadas.</param>
        /// <returns>Una instancia de la entidad de dominio <see cref="Sale"/>.</returns>
        public Sale ToDomain(IEnumerable<DetalleVentaEntity> details)
        {
            var sale = new Sale(@this.VentaID, @this.Folio)
            {
                SaleDate = @this.FechaVenta,
                Status = (SaleStatus)@this.Estatus
            };

            // Mapeo profundo de detalles
            foreach (var detailEntity in details)
            {
                // El UnitPrice se preserva del valor histórico de la entidad
                var detail = detailEntity.ToDomain();
                
                // Usamos el método LoadDetail para evitar reflexión y mantener compatibilidad AOT
                sale.LoadDetail(detail);
            }

            return sale;
        }
    }
}

/// <summary>
/// Extensiones para el mapeo de detalles individuales.
/// </summary>
public static class SaleDetailMapperExtensions
{
    extension (DetalleVentaEntity @this)
    {
        /// <summary>
        /// Convierte una entidad de base de datos en un objeto de dominio de detalle.
        /// </summary>
        public SaleDetail ToDomain()
        {
            // El dominio requiere un Product. Creamos uno con la info disponible.
            var skeletonProduct = new Product(@this.ProductoID, "Producto #" + @this.ProductoID, "SKU-N/A")
            {
                Price = @this.PrecioUnitario
            };

            return new SaleDetail(skeletonProduct, @this.Cantidad)
            {
                DetalleID = @this.DetalleID,
                UnitPrice = @this.PrecioUnitario
            };
        }
    }
}

/// <summary>
/// Provee extensiones para transformar el Dominio hacia la Infraestructura.
/// </summary>
public static class SaleDomainMapperExtensions
{
    extension (Sale @this)
    {
        /// <summary>
        /// Transforma el objeto de dominio Sale en su representación de persistencia.
        /// </summary>
        public VentaEntity ToEntity() => new(@this.SaleID, @this.Folio)
        {
            FechaVenta = @this.SaleDate,
            TotalArticulos = @this.TotalItems,
            TotalVenta = @this.TotalSale,
            Estatus = (byte)@this.Status
        };

        /// <summary>
        /// Extrae y transforma los detalles del dominio a entidades de persistencia.
        /// </summary>
        public IEnumerable<DetalleVentaEntity> ToDetailEntities()
        {
            return @this.Details.Select(d => d.ToEntity(@this.SaleID));
        }
    }
}

/// <summary>
/// Extensiones para transformar SaleDetail a DetalleVentaEntity.
/// </summary>
public static class SaleDetailDomainMapperExtensions
{
    extension (SaleDetail @this)
    {
        /// <summary>
        /// Transforma un detalle de dominio en una entidad de persistencia.
        /// </summary>
        /// <param name="ventaId">ID de la venta padre.</param>
        public DetalleVentaEntity ToEntity(int ventaId) => new(@this.DetalleID, ventaId, @this.ProductID)
        {
            PrecioUnitario = @this.UnitPrice,
            Cantidad = @this.Quantity,
            TotalDetalle = @this.TotalDetail
        };
    }
}
