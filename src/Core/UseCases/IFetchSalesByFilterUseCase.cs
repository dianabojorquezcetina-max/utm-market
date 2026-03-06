using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Contract for retrieving sales based on specific domain filtering criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the search logic based on the provided filter.
    /// </summary>
    /// <param name="filter">The domain filter containing search criteria.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An asynchronous stream of matching <see cref="Sale"/> objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}

/// <summary>
/// Semantic helpers for filtered sales queries using C# 14 Extension Blocks.
/// </summary>
public static class SalesByFilterUseCaseExtensions
{
    extension (IFetchSalesByFilterUseCase @this)
    {
        /// <summary>
        /// Quick search for a sale using its unique folio.
        /// </summary>
        public IAsyncEnumerable<Sale> FetchByFolioAsync(string folio, CancellationToken ct = default)
            => @this.ExecuteAsync(new SaleFilter { Folio = folio }, ct);

        /// <summary>
        /// Retrieves all sales with a specific status.
        /// </summary>
        public IAsyncEnumerable<Sale> FetchByStatusAsync(SaleStatus status, CancellationToken ct = default)
            => @this.ExecuteAsync(new SaleFilter { Status = status }, ct);

        /// <summary>
        /// Retrieves sales within a specific date range.
        /// </summary>
        public IAsyncEnumerable<Sale> FetchByDateRangeAsync(DateTime start, DateTime end, CancellationToken ct = default)
            => @this.ExecuteAsync(new SaleFilter(start, end), ct);
    }
}
