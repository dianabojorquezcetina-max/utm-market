using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Contract for retrieving a single sale record by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the logic to find a sale by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>The <see cref="Sale"/> aggregate if found; otherwise, null.</returns>
    ValueTask<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Semantic helpers for single sale queries using C# 14 Extension Blocks.
/// </summary>
public static class SaleByIdUseCaseExtensions
{
    extension (IFetchSaleByIdUseCase @this)
    {
        /// <summary>
        /// Checks if a sale exists without returning the full aggregate.
        /// </summary>
        public async ValueTask<bool> ExistsAsync(int id, CancellationToken ct = default)
            => (await @this.ExecuteAsync(id, ct)) != null;
    }
}
