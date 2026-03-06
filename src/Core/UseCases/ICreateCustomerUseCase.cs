using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Caso de uso para registrar un nuevo cliente en el sistema.
/// </summary>
public interface ICreateCustomerUseCase
{
    /// <summary>
    /// Ejecuta el registro de un cliente.
    /// </summary>
    /// <param name="customer">Datos del cliente a crear.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El cliente persistido con su ID asignado.</returns>
    Task<Customer> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default);
}
