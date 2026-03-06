namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla 'Producto'. Optimizado para Native AOT.
/// </summary>
/// <param name="productoID">ID autonumérico.</param>
/// <param name="sku">SKU único.</param>
public partial class ProductoEntity(int productoID, string sku)
{
    public int ProductoID { get; } = productoID;
    public string SKU { get; } = sku;

    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    /// <summary>
    /// Refleja CK_Producto_Precio.
    /// </summary>
    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    /// <summary>
    /// Refleja CK_Producto_Stock.
    /// </summary>
    public int Stock
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }
}
