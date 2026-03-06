using System;

namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla 'Venta'. Optimizado para Native AOT.
/// </summary>
/// <param name="ventaID">ID autonumérico.</param>
/// <param name="folio">Folio único.</param>
public partial class VentaEntity(int ventaID, string folio)
{
    public int VentaID { get; } = ventaID;
    public string Folio { get; } = folio;

    public DateTime FechaVenta { get; set; } = DateTime.Now;

    /// <summary>
    /// Refleja CK_Venta_TotalArticulos.
    /// </summary>
    public int TotalArticulos
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    /// <summary>
    /// Refleja CK_Venta_TotalVenta.
    /// </summary>
    public decimal TotalVenta
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    /// <summary>
    /// Refleja CK_Venta_Estatus (1: Pendiente, 2: Completada, 3: Cancelada).
    /// </summary>
    public byte Estatus
    {
        get => field;
        set => field = (value >= 1 && value <= 3) ? value : (byte)1;
    }
}
