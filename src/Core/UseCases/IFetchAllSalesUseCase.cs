using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Contract for retrieving all sales records in the system.
/// Optimized for high-performance streaming using IAsyncEnumerable.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the logic to fetch all sales.
    /// </summary>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous stream of <see cref="Sale"/> objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default);
}
