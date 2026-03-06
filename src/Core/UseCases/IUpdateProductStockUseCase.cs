namespace UTM_Market.Core.UseCases;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Specific Use Case to update only the available stock of a product.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the atomic update of the stock.
    /// </summary>
    ValueTask<bool> ExecuteAsync(int id, int newStock, CancellationToken ct = default);
}
