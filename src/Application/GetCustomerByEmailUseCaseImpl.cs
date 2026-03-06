using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

/// <summary>
/// Implementación del caso de uso para buscar un cliente por su correo electrónico.
/// </summary>
/// <param name="repository">Repositorio de clientes.</param>
public sealed class GetCustomerByEmailUseCaseImpl(ICustomerRepository repository) : IGetCustomerByEmailUseCase
{
    private readonly ICustomerRepository _repository = repository;

    /// <inheritdoc />
    public async Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _repository.GetByEmailAsync(email, cancellationToken);
    }
}
