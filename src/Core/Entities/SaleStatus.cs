namespace UTM_Market.Core.Entities;

/// <summary>
/// Representa los posibles estados de una venta en el flujo de negocio.
/// </summary>
public enum SaleStatus : byte
{
    /// <summary>
    /// Venta iniciada pero no procesada.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Venta finalizada y pagada satisfactoriamente.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Venta cancelada por el usuario o sistema.
    /// </summary>
    Cancelled = 3
}
