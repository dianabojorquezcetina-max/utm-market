namespace UTM_Market.Core.Repositories;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

/// <summary>
/// Defines the repository contract for the 'Sale' aggregate root.
/// Optimized for high-performance streaming and Native AOT compatibility.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales as an asynchronous stream.
    /// Uses .NET 10 AsyncEnumerable to minimize memory footprint during large data fetches.
    /// </summary>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An <see cref="IAsyncEnumerable{Sale}"/> of all sales.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a specific sale by its unique database identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>The <see cref="Sale"/> aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for sales that match the specified filtering criteria.
    /// </summary>
    /// <param name="filter">An object containing the search criteria (Date range, Folio, Status).</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An <see cref="IAsyncEnumerable{Sale}"/> of sales matching the filter.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new sale aggregate into the store.
    /// </summary>
    /// <param name="sale">The domain object to be persisted.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>The persisted <see cref="Sale"/> object including its generated identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale aggregate and its associated details.
    /// </summary>
    /// <param name="sale">The sale object with updated data.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>True if the update was successful; otherwise, false.</returns>
    Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
