namespace UTM_Market.Core.UseCases;

using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;

/// <summary>
/// Use Case to search products based on criteria.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes the business logic to filter products.
    /// </summary>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
