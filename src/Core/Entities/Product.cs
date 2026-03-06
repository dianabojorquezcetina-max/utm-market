namespace UTM_Market.Core.Entities;

/// <summary>
/// Entidad pura de dominio que representa un Producto en el catálogo.
/// </summary>
/// <param name="productID">Identificador único del producto.</param>
/// <param name="name">Nombre comercial del producto.</param>
/// <param name="sku">Código SKU único.</param>
public class Product(int productID, string name, string sku)
{
    public int ProductID { get; } = productID;
    public string Name { get; set; } = name;
    public string SKU { get; } = sku;
    public string? Brand { get; set; }

    /// <summary>
    /// El precio de venta al público. No puede ser inferior a 0.
    /// </summary>
    public decimal Price 
    { 
        get => field; 
        set => field = value < 0 ? 0 : value; 
    }

    /// <summary>
    /// Existencias disponibles en almacén. No puede ser inferior a 0.
    /// </summary>
    public int Stock 
    { 
        get => field; 
        set => field = value < 0 ? 0 : value; 
    }
}
