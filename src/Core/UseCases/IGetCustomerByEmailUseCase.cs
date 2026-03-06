using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Caso de uso para buscar un cliente por su correo electrónico.
/// </summary>
public interface IGetCustomerByEmailUseCase
{
    /// <summary>
    /// Ejecuta la búsqueda de un cliente.
    /// </summary>
    /// <param name="email">Email a buscar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El cliente si existe, de lo contrario null.</returns>
    Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default);
}
