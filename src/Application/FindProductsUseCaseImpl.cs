namespace UTM_Market.Application;

using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to find products by filter.
/// </summary>
public sealed class FindProductsUseCaseImpl(IProductRepository productRepository) : IFindProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return productRepository.FindAsync(filter, ct);
    }
}
