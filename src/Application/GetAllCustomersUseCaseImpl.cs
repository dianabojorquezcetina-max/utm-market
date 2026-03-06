using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

/// <summary>
/// Implementación del caso de uso para listar todos los clientes.
/// </summary>
/// <param name="repository">Repositorio de clientes.</param>
public sealed class GetAllCustomersUseCaseImpl(ICustomerRepository repository) : IGetAllCustomersUseCase
{
    private readonly ICustomerRepository _repository = repository;

    /// <inheritdoc />
    public IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
