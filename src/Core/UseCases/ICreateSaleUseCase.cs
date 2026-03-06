using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Contract for orchestrating the creation and persistence of a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the creation logic, ensuring domain invariants and persistence.
    /// </summary>
    /// <param name="sale">The sale aggregate to create.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>The created <see cref="Sale"/> with its assigned identity.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}
