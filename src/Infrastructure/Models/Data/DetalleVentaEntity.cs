namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla 'DetalleVenta'. Optimizado para Native AOT.
/// </summary>
/// <param name="detalleID">ID autonumérico.</param>
/// <param name="ventaID">ID de la venta asociada.</param>
/// <param name="productoID">ID del producto asociado.</param>
public partial class DetalleVentaEntity(int detalleID, int ventaID, int productoID)
{
    public int DetalleID { get; } = detalleID;
    public int VentaID { get; } = ventaID;
    public int ProductoID { get; } = productoID;

    /// <summary>
    /// Refleja CK_DetalleVenta_Precio.
    /// </summary>
    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    /// <summary>
    /// Refleja CK_DetalleVenta_Cantidad.
    /// </summary>
    public int Cantidad
    {
        get => field;
        set => field = value < 1 ? 1 : value;
    }

    /// <summary>
    /// Refleja CK_DetalleVenta_Total.
    /// </summary>
    public decimal TotalDetalle
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }
}
