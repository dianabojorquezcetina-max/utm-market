namespace UTM_Market.Core.UseCases;

using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;

/// <summary>
/// Use Case to retrieve all products in the system.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the business logic to get all products.
    /// </summary>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
