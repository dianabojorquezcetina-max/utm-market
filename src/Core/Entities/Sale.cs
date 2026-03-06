using System;
using System.Collections.Generic;
using System.Linq;

namespace UTM_Market.Core.Entities;

/// <summary>
/// Representa el encabezado de una venta comercial en el sistema.
/// </summary>
/// <param name="saleID">ID único de la venta.</param>
/// <param name="folio">Folio único para rastreo de negocio.</param>
public class Sale(int saleID, string folio)
{
    public int SaleID { get; } = saleID;
    public string Folio { get; } = folio;
    
    /// <summary>
    /// Fecha de la venta, inicializada automáticamente al momento de creación.
    /// </summary>
    public DateTime SaleDate { get; init; } = DateTime.Now;

    /// <summary>
    /// Estado actual del flujo de la venta.
    /// </summary>
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// Listado de artículos contenidos en esta venta.
    /// </summary>
    private readonly List<SaleDetail> _details = [];
    public IReadOnlyList<SaleDetail> Details => _details;

    /// <summary>
    /// Suma dinámica de todos los artículos incluidos en los detalles.
    /// </summary>
    public int TotalItems => _details.Sum(d => d.Quantity);

    /// <summary>
    /// Suma dinámica del importe total de la venta.
    /// </summary>
    public decimal TotalSale => _details.Sum(d => d.TotalDetail);

    /// <summary>
    /// Agrega un producto a la venta creando el detalle correspondiente.
    /// </summary>
    /// <param name="product">Producto a vender.</param>
    /// <param name="quantity">Cantidad.</param>
    public void AddDetail(Product product, int quantity)
    {
        _details.Add(new SaleDetail(product, quantity));
    }

    /// <summary>
    /// Carga un detalle existente en la venta. Uso exclusivo para hidratación/mapeo.
    /// </summary>
    /// <param name="detail">El detalle ya construido.</param>
    public void LoadDetail(SaleDetail detail)
    {
        _details.Add(detail);
    }
}
