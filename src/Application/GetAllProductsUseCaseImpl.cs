namespace UTM_Market.Application;

using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to retrieve all products.
/// </summary>
public sealed class GetAllProductsUseCaseImpl(IProductRepository productRepository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default)
    {
        return productRepository.GetAllAsync(ct);
    }
}
