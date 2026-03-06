using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Define el contrato para el caso de uso de alertas de inventario crítico.
/// Provee un flujo asíncrono de productos que se encuentran bajo un umbral de stock específico.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Ejecuta la lógica para identificar productos con existencias insuficientes.
    /// </summary>
    /// <param name="threshold">Cantidad máxima de existencias para considerar una alerta.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>Un flujo asíncrono de productos que cumplen la condición crítica.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken cancellationToken = default);
}
