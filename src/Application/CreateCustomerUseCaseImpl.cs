using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

/// <summary>
/// Implementación del caso de uso para crear un nuevo cliente.
/// </summary>
/// <param name="repository">Repositorio de clientes.</param>
public sealed class CreateCustomerUseCaseImpl(ICustomerRepository repository) : ICreateCustomerUseCase
{
    private readonly ICustomerRepository _repository = repository;

    /// <inheritdoc />
    public async Task<Customer> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        return await _repository.AddAsync(customer, cancellationToken);
    }
}
