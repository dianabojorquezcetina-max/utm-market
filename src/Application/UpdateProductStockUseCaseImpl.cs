namespace UTM_Market.Application;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to update product stock.
/// </summary>
public sealed class UpdateProductStockUseCaseImpl(IProductRepository productRepository) : IUpdateProductStockUseCase
{
    public async ValueTask<bool> ExecuteAsync(int id, int newStock, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentException("Invalid product ID.", nameof(id));
        if (newStock < 0) throw new ArgumentException("Stock cannot be negative.", nameof(newStock));

        return await productRepository.UpdateStockAsync(id, newStock, ct);
    }
}
