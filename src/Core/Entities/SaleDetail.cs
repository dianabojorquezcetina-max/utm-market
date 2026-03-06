namespace UTM_Market.Core.Entities;

/// <summary>
/// Representa el detalle de un artículo específico dentro de una venta.
/// </summary>
/// <param name="product">Referencia obligatoria al producto vendido.</param>
/// <param name="quantity">Cantidad solicitada.</param>
public class SaleDetail(Product product, int quantity)
{
    public int DetalleID { get; init; }
    public int ProductID { get; } = product.ProductID;
    public string ProductName { get; } = product.Name;
    
    /// <summary>
    /// El precio capturado al momento de la venta para preservar el histórico.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;

    /// <summary>
    /// Cantidad solicitada. Se asegura de que no sea negativa.
    /// </summary>
    public int Quantity { get; set; } = quantity < 0 ? 0 : quantity;

    /// <summary>
    /// Propiedad calculada para el total de la línea de detalle.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
