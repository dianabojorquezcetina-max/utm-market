using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Contract for updating ONLY the status of an existing sale.
/// Follows the Interface Segregation Principle by isolating status updates from full updates.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Updates the status of a specific sale.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="newStatus">The new status to apply.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>True if the status was successfully updated; otherwise, false.</returns>
    Task<bool> ExecuteAsync(int id, SaleStatus newStatus, CancellationToken cancellationToken = default);
}

/// <summary>
/// Semantic helpers for status updates using C# 14 Extension Blocks.
/// </summary>
public static class SaleStatusUseCaseExtensions
{
    extension (IUpdateSaleStatusUseCase @this)
    {
        /// <summary>
        /// Specialized helper to mark a sale as Completed.
        /// </summary>
        public Task<bool> MarkAsCompletedAsync(int id, CancellationToken ct = default) 
            => @this.ExecuteAsync(id, SaleStatus.Completed, ct);

        /// <summary>
        /// Specialized helper to mark a sale as Cancelled.
        /// </summary>
        public Task<bool> CancelAsync(int id, CancellationToken ct = default) 
            => @this.ExecuteAsync(id, SaleStatus.Cancelled, ct);
    }
}
