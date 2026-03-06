using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Caso de uso para obtener todos los clientes registrados.
/// </summary>
public interface IGetAllCustomersUseCase
{
    /// <summary>
    /// Ejecuta el flujo para obtener el listado completo de clientes.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de clientes.</returns>
    IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default);
}
